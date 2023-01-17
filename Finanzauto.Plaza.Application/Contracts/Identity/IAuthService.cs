
using Finanzauto.Plaza.Application.Models.Identity;

namespace Finanzauto.Plaza.Application.Contracts.Identity
{
    public interface IAuthService
    {
        Task<AuthResponse> Login(AuthRequest request);
        Task<RegistrationResponse> Register(RegistrationRequest request);
        Task<AuthResponse> RefreshToken(TokenRequest request);
        Task<string> ChangePassword(ChangePassword request);
        Task<bool> SendEmailPasswordRecovery(string email);
        Task<string> ValidateTokenPasswordRecovery(Guid token);
        Task<bool> ResetPassword(ResetPassword request);
        Task<List<Role>> GetRoles();
        Task<List<User>> GetUsers(string UserId);
        Task<string> GetRoleIdByName(string RoleName);

    }
}
