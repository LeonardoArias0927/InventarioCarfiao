using Finanzauto.Plaza.Application.Contracts.Identity;
using Finanzauto.Plaza.Application.Contracts.Persistence;
using Finanzauto.Plaza.Application.Features.Configurations.Queries.GetConfigurationByKey;
using Finanzauto.Plaza.Application.Models.Identity;
using Finanzauto.Plaza.Identity.Models;
using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore.Metadata.Internal;

namespace Finanzauto.Plaza.API.Controllers
{
    [ApiController]
    [Route("api/[Controller]")]
    public class AccountController : ControllerBase
    {
        private readonly IAuthService _authService;
        public AccountController(IAuthService authService)
        {
            _authService = authService;
        }

        [HttpPost("Login")]
        public async Task<ActionResult<AuthResponse>> Login([FromBody] AuthRequest request)
        {
            return Ok(await _authService.Login(request));
        }

        [HttpPost("Register")]
        public async Task<ActionResult<RegistrationResponse>> Register([FromBody] RegistrationRequest request)
        {
            return Ok(await _authService.Register(request));
        }

        [HttpPost("RefreshToken")]
        public async Task<ActionResult<AuthResponse>> RefreshToken([FromBody] TokenRequest request)
        {
            return Ok(await _authService.RefreshToken(request));
        }

        [HttpGet("GetRoles")]
        #if !DEBUG
            [Authorize(Roles = "Administrator")]
        #endif
        public async Task<ActionResult<AuthResponse>> GetRoles()
        {
            return Ok(await _authService.GetRoles());
        }

        [HttpPost("ChangePassword")]
#if !DEBUG
            [Authorize(Roles = "Administrator")]
#endif
        public async Task<ActionResult<string>> ChangePassword(ChangePassword request)
        {
            if (!ModelState.IsValid)
                return BadRequest(ModelState);

            return Ok(await _authService.ChangePassword(request));
        }

        [HttpGet("SendEmailPasswordRecovery/{email}")]
        public async Task<ActionResult<bool>> SendEmailPasswordRecovery(string email)
        {
            return await _authService.SendEmailPasswordRecovery(email);
        }

        [HttpGet("ValidateTokenPasswordRecovery/{token}")]
        public async Task<ActionResult<string>> ValidateTokenPasswordRecovery(Guid token)
        {
            return await _authService.ValidateTokenPasswordRecovery(token);
        }

        [HttpPost("ResetPassword")]
        public async Task<ActionResult<bool>> ResetPassword(ResetPassword request)
        {
            if (!ModelState.IsValid)
                return BadRequest(ModelState);

            return await _authService.ResetPassword(request);
        }

    }
}
