using Finanzauto.Plaza.Application.Contracts.Identity;
using Finanzauto.Plaza.Application.Contracts.Persistence;
using Finanzauto.Plaza.Application.Models.Identity;
using Finanzauto.Plaza.Identity.Models;
using Finanzauto.Plaza.Identity.Persistence;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Microsoft.IdentityModel.Tokens;
using System.IdentityModel.Tokens.Jwt;
using System.Text;
using System.Security.Claims;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Options;
using Finanzauto.Plaza.Application.Exceptions;
using Finanzauto.Plaza.Domain;
using Finanzauto.Plaza.Application.Features.Shared.Mail;
using Newtonsoft.Json;
using Newtonsoft.Json.Linq;
using MediatR;
using Finanzauto.Plaza.Application.Features.Configurations.Queries.GetConfigurationByKey;

namespace Finanzauto.Plaza.Identity.Services
{
    public class AuthService : IAuthService
    {
        private readonly UserManager<ApplicationUser> _userManager;
        private readonly SignInManager<ApplicationUser> _signInManager;
        private readonly RoleManager<IdentityRole> _roleManager;
        private readonly JWTSettings _jwtSettings;
        private readonly PlazaIdentityContext _context;
        private readonly TokenValidationParameters _tokenValidationParameters;
        private readonly IUnitOfWork _unitOfWork;
        private readonly IMediator _mediator;
        private readonly ILogger<AuthService> _logger;

        public AuthService(UserManager<ApplicationUser> userManager, SignInManager<ApplicationUser> signInManager
            , RoleManager<IdentityRole> roleManager, IOptions<JWTSettings> jtwSettings, PlazaIdentityContext context
            , TokenValidationParameters tokenValidationParameters, IUnitOfWork unitOfWork, IMediator mediator
            , ILogger<AuthService> logger)
        {
            _userManager = userManager;
            _signInManager = signInManager;
            _roleManager = roleManager;
            _jwtSettings = jtwSettings.Value;
            _context = context;
            _tokenValidationParameters = tokenValidationParameters;
            _unitOfWork = unitOfWork;
            _mediator = mediator;
            _logger = logger;
        }
        public async Task<AuthResponse> Login(AuthRequest request)
        {
            var user = await _userManager.Users.FirstOrDefaultAsync(u => u.UserName == request.IdentificationNumber);
            if (user == null)
                throw new BadRequestException($"No se encontró un usuario con el número de identificación '{request.IdentificationNumber}'.");

            var result = await _signInManager.PasswordSignInAsync(user, request.Password,false,lockoutOnFailure: false);
            if (!result.Succeeded)
                throw new BadRequestException("Credenciales incorrectas. Verifique su usuario y contraseña.");

            var token = await GenerateToken(user);
            var roles = await _userManager.GetRolesAsync(user);
            var authResponse = new AuthResponse
            {
                UserId = user.Id,
                Token = token.Item1,
                RefreshToken = token.Item2,
                IdentityNumber = request.IdentificationNumber,
                RoleName = roles.FirstOrDefault(),
                RoleId = await GetRoleIdByName(roles.FirstOrDefault())
            };
            return authResponse;
        }

        public async Task<RegistrationResponse> Register(RegistrationRequest request)
        {
            var existingUser = await _userManager.Users.FirstOrDefaultAsync(u => u.UserName == request.IdentificationNumber);
            if (existingUser != null)
                throw new BadRequestException($"Ya existe un usuario registrado con este número de identificación.");

            var existingEmail = await _userManager.FindByEmailAsync(request.Email);
            if (existingEmail != null)
                throw new BadRequestException($"Ya existe un usuario registrado con este correo electrónico.");

            var user = new ApplicationUser
            {
                Email = request.Email,
                Name = request.Name,
                LastName = request.LastName,
                UserName = request.IdentificationNumber,
                EmailConfirmed = true
            };

            var result = await _userManager.CreateAsync(user, request.Password);
            if (result.Succeeded)
            {
                var token = await GenerateToken(user);

                var role = await _roleManager.FindByIdAsync(request.RoleId);
                           await _userManager.AddToRoleAsync(user, role.Name);

                var roles = await _userManager.GetRolesAsync(user);

                return new RegistrationResponse
                {
                    UserId = user.Id,
                    IdentityNumber = user.UserName,
                    Token = token.Item1,
                    RefreshToken = token.Item2,
                    RoleList = roles.ToList()
                };
            }
            throw new BadRequestException($"{String.Join(" ", result.Errors.Select(s => s.Description).ToArray())}");
        }

        private async Task<Tuple<string, string>> GenerateToken(ApplicationUser user)
        {
            var jwtTokenHandler = new JwtSecurityTokenHandler();
            var symmetricSecurityKey = new SymmetricSecurityKey(Encoding.ASCII.GetBytes(_jwtSettings.Key));

            var userClaims = await _userManager.GetClaimsAsync(user);
            var roles = await _userManager.GetRolesAsync(user);

            var roleClaims = new List<Claim>();
            foreach (var role in roles)
                roleClaims.Add(new Claim(ClaimTypes.Role, role));

            var claimsIdentity = new[]
            {
                new Claim("Id", user.Id),
                new Claim(JwtRegisteredClaimNames.Email, user.Email),
                new Claim(JwtRegisteredClaimNames.Sub, user.Email),
                new Claim(JwtRegisteredClaimNames.Jti, Guid.NewGuid().ToString())
            }
            .Union(userClaims)
            .Union(roleClaims);

            var tokenDescriptor = new SecurityTokenDescriptor
            {
                Subject = new ClaimsIdentity(
                    claimsIdentity
                ),
                Expires = DateTime.Now.Add(_jwtSettings.ExpireTime),
                NotBefore = DateTime.Now,
                SigningCredentials = new SigningCredentials(symmetricSecurityKey, SecurityAlgorithms.HmacSha256Signature)
            };

            var token = jwtTokenHandler.CreateToken(tokenDescriptor);
            var jwtToken = jwtTokenHandler.WriteToken(token);

            var refreshToken = new RefreshToken
            {
                JwtId = token.Id,
                IsUsed = false,
                IsRevoked = false,
                UserId = user.Id,
                CreatedDate = DateTime.Now,
                ExpireDate = DateTime.Now.AddDays(_jwtSettings.RefreshTokenDurationInDays),
                Token = $"{GenerateRandomTokenCharacters(_jwtSettings.RefreshTokenCaracterLenght)}{Guid.NewGuid()}"
            };

            await _context.RefreshTokens.AddAsync(refreshToken);
            await _context.SaveChangesAsync();

            return new Tuple<string, string>(jwtToken, refreshToken.Token);   

        }

        private string GenerateRandomTokenCharacters(int lenght)
        {
            var random = new Random();
            var chars = "ABCDEFGHIJKLMNOPQRSTUVWXYZabcdefghijklmnopqrstuvwxyz0123456789"; 
            return new string(Enumerable.Repeat(chars,lenght)
                .Select(s => s[random.Next(s.Length)]).ToArray());
        }

        public async Task<AuthResponse> RefreshToken(TokenRequest request)
        {
            var jwtTokenHandler = new JwtSecurityTokenHandler();
            var tokenValidationParamsClone = _tokenValidationParameters.Clone();
            tokenValidationParamsClone.ValidateLifetime = false;

            try
            {
                //Validation: token format is correct
                var tokenVerification = jwtTokenHandler.ValidateToken(
                    request.Token,
                    tokenValidationParamsClone,
                    out var validatedToken
                );

                //validation: verifies encryption
                if (validatedToken is JwtSecurityToken jwtSecurityToken)
                {
                    var result = jwtSecurityToken.Header.Alg.Equals(
                        SecurityAlgorithms.HmacSha256,
                        StringComparison.InvariantCultureIgnoreCase
                    );

                    if (result == false)
                        throw new BadRequestException($"El token tiene errores de cifrado.");
                }

                //validation: token expiration date verification
                var _ExpiryDate = long.Parse(tokenVerification.Claims.FirstOrDefault(c => c.Type == JwtRegisteredClaimNames.Exp).Value);
                var expiryDate = UnixTimeStampToDateTime(_ExpiryDate);

                //validation: token already exist in database
                var storedToken = await _context.RefreshTokens!.FirstOrDefaultAsync(t => t.Token == request.RefreshToken);
                if (storedToken is null)
                    throw new BadRequestException($"No se encontró el token de actualización.");

                //validation: if token is already used
                if (storedToken.IsUsed)
                    throw new BadRequestException($"El token de actualización ya fue utilizado.");

                //validation: if token is revoked
                if (storedToken.IsRevoked)
                    throw new BadRequestException($"El token de actualización fue revocado.");

                //validation: token id
                var jti = tokenVerification.Claims.FirstOrDefault(c => c.Type == JwtRegisteredClaimNames.Jti).Value;
                if (storedToken.JwtId != jti)
                    throw new BadRequestException($"El token no es válido.");

                //validation: token expiry date
                if (storedToken.ExpireDate < DateTime.Now)
                    throw new BadRequestException($"El token de actualización expiró.");

                storedToken.IsUsed = true;
                _context.RefreshTokens!.Update(storedToken);    
                await _context.SaveChangesAsync();

                var user = await _userManager.FindByIdAsync(storedToken.UserId);
                var token = await GenerateToken(user);
                var roles = await _userManager.GetRolesAsync(user);

                return new AuthResponse
                {
                    UserId = user.Id,
                    Token = token.Item1,
                    RefreshToken = token.Item2,
                    RoleName = roles.FirstOrDefault(),
                    IdentityNumber = user.UserName,
                    RoleId = await GetRoleIdByName(roles.FirstOrDefault())
                };
            }
            catch (Exception ex)
            {
                if (ex.Message.Contains("Lifetime validation failed. The token is expired"))
                    throw new BadRequestException($"El token expiró, inicie sesión nuevamente.");
                else
                {
                    _logger.LogError(ex, "Error validando el token de actualización.");
                    throw new BadRequestException("El token tiene errores, inicie sesión nuevamente.");
                }
            }
        }

        private DateTime UnixTimeStampToDateTime(long unixTimeStamp)
        {
            var dateTimeVal = new DateTime(1970, 1, 1, 0, 0, 0, 0, DateTimeKind.Local);//utc
            dateTimeVal = dateTimeVal.AddSeconds(unixTimeStamp).ToUniversalTime();
            return dateTimeVal;
        }

        public async Task<List<Role>> GetRoles()
        {
            var roles = await _roleManager.Roles.Select(r => new Role { Id = r.Id, Name = r.Name }).ToListAsync();
            if (!roles.Any())
                throw new NotFoundException($"No se encontraron roles registrados.");
            return roles;
        }

        public async Task<string> ChangePassword(ChangePassword request)
        {
            ApplicationUser user = await _userManager.FindByIdAsync(request.UserId);
            if (request.CurrentPassword == request.NewPassword)
                throw new BadRequestException("La contraseña nueva no puede ser igual a la contraseña actual");

            if (!_userManager.CheckPasswordAsync(user, request.CurrentPassword).Result)
                throw new BadRequestException("La contraseña actual no es correcta.");

            var result = await _userManager.ChangePasswordAsync(user, request.CurrentPassword, request.NewPassword);

            if (!result.Succeeded)
            {
                string errors = "";
                foreach (var item in result.Errors)
                {
                    errors += " " + item.Description;
                }
                throw new BadRequestException("No se pudo completar la operación: " + errors);
            }

            return "La contraseña se cambio exitosamente.";
        }

        public async Task<bool> SendEmailPasswordRecovery(string email)
        {
            ApplicationUser user = await _userManager.FindByEmailAsync(email);

            if (user == null)
                throw new BadRequestException("No se encontró ningún usuario con ese correo.");

            var configEmail = _mediator.Send(new GetConfigurationByKeyQuery("EmailPasswordRecovery")).Result; 

            if (configEmail == null)
                throw new NotFoundException("No se encontró la configuración SMTP para la recuperación de contraseña.");

            configEmail.Value = configEmail.Value.Replace("{to}", email);
            Mail configEmailJSON = JsonConvert.DeserializeObject<Mail>(configEmail.Value.Replace(@"\""", "'"));

            DateTime expirationDate = DateTime.Now.AddMinutes(configEmailJSON.Minutes);
            PasswordRecovery recovery = new PasswordRecovery()
            {
                Email = email,
                IsUsed = false,
                ExpirationDate = expirationDate,
                CreatedDate = DateTime.Now,
                CreatedBy = "system"
            };

            var result = await _context.PasswordRecoveries.AddAsync(recovery);
            await _context.SaveChangesAsync();

            configEmailJSON.Body = configEmailJSON.Body.Replace("{url}", "'" + configEmailJSON.Url + "'");
            configEmailJSON.Body = configEmailJSON.Body.Replace("{token}", result.Entity.RecoveryId.ToString());

            return MailManager.Send(configEmailJSON);
        }

        public async Task<string> ValidateTokenPasswordRecovery(Guid token)
        {
            var passwordRecovery = await _context.PasswordRecoveries!.FirstOrDefaultAsync(t => t.RecoveryId == token);

            if (passwordRecovery == null)
                throw new NotFoundException("El token de recuperación es inválido.");

            if (passwordRecovery.ExpirationDate < DateTime.Now)
                throw new NotFoundException("Ha caducado la fecha de expiración.");

            if (passwordRecovery.IsUsed)
                throw new NotFoundException("Este enlace ya no es válido para la restauración de la contraseña.");

            ApplicationUser user = await _userManager.FindByEmailAsync(passwordRecovery.Email);

            if (user == null)
                throw new NotFoundException("El usuario es incorrecto o no existe.");

            var resetToken = await _userManager.GeneratePasswordResetTokenAsync(user);

            passwordRecovery.ResetToken = resetToken;   
            passwordRecovery.LastModifiedDate = DateTime.Now;
            passwordRecovery.LastModifiedBy = "system";

            _context.PasswordRecoveries.Update(passwordRecovery);
            await _context.SaveChangesAsync();

            return resetToken;
        } 

        public async Task<bool> ResetPassword(ResetPassword request)
        {
            PasswordRecovery passwordRecovery = await _context.PasswordRecoveries!.FirstOrDefaultAsync(t => t.ResetToken == request.ResetToken);

            if (passwordRecovery == null)
                throw new NotFoundException("El token de recuperación es inválido.");

            ApplicationUser user = await _userManager.FindByEmailAsync(passwordRecovery.Email);

            if (user == null)
                throw new NotFoundException("El usuario es incorrecto o no existe.");

            var changePass = await _userManager.ResetPasswordAsync(user, request.ResetToken, request.NewPassword);

            if (!changePass.Succeeded)
            {
                string errors = "";
                foreach (var item in changePass.Errors)
                {
                    errors += " " + item.Description;
                }
                throw new BadRequestException("No se pudo completar la operación: " + errors);
            }

            passwordRecovery.IsUsed = true;
            passwordRecovery.LastModifiedDate = DateTime.Now;
            passwordRecovery.LastModifiedBy = "system";

            var result = _context.PasswordRecoveries.Update(passwordRecovery);
            await _context.SaveChangesAsync();

            return true;
        }

        public async Task<List<User>> GetUsers(string? UserId)
        {
            var users = await _userManager.Users
                .Select(r => new User { Id = r.Id, Name = r.Name , LastName = r.LastName})
                .Where(x => (String.IsNullOrEmpty(UserId) || x.Id == UserId)).ToListAsync();
            if (!users.Any()) throw new NotFoundException($"No se encontraron usuarios registrados");
            return users;
        }

        public async Task<string> GetRoleIdByName(string RoleName)
        {
            var role = _roleManager.Roles.Select(r => new Role { Id = r.Id, Name = r.Name }).Where(r => r.Name == RoleName).FirstOrDefault();
            if (role == null) throw new NotFoundException($"No se encontró el rol indicado.");
            return role.Id;
        }
    }
}
