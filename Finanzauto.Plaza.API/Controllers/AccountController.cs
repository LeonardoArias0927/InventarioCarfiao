using Finanzauto.Plaza.API.Filters;
using Finanzauto.Plaza.Application.Contracts.Identity;
using Finanzauto.Plaza.Application.Contracts.Persistence;
using Finanzauto.Plaza.Application.Exceptions;
using Finanzauto.Plaza.Application.Models.Identity;
using Finanzauto.Plaza.Identity.Models;
using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore.Metadata.Internal;

namespace Finanzauto.Plaza.API.Controllers
{
    [Authorize]
    [ApiController]
    [Route("api/[Controller]")]
    public class AccountController : ControllerBase
    {
        private readonly IAuthService _authService;
        private readonly IMediator _mediator;

        public AccountController(IAuthService authService, IMediator mediator)
        {
            _authService = authService;
            _mediator = mediator;
        }

        [AllowAnonymous]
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

        [AllowAnonymous]
        [HttpPost("RefreshToken")]
        public async Task<ActionResult<AuthResponse>> RefreshToken([FromBody] TokenRequest request)
        {
            return Ok(await _authService.RefreshToken(request));
        }

        [HttpGet("GetRoles")]
        [AllowAnonymous]
        [ApiKey]
        public async Task<ActionResult<AuthResponse>> GetRoles()
        {
            return Ok(await _authService.GetRoles());
        }

        [HttpPost("ChangePassword")]
        public async Task<ActionResult<string>> ChangePassword(ChangePassword request)
        {
            if (!ModelState.IsValid)
                return BadRequest(ModelState);

            return Ok(await _authService.ChangePassword(request));
        }

        [AllowAnonymous]
        [HttpGet("SendEmailPasswordRecovery/{email}")]
        public async Task<ActionResult<bool>> SendEmailPasswordRecovery(string email)
        {
            return await _authService.SendEmailPasswordRecovery(email);
        }

        [AllowAnonymous]
        [HttpGet("ValidateTokenPasswordRecovery/{token}")]
        public async Task<ActionResult<string>> ValidateTokenPasswordRecovery(Guid token)
        {
            return await _authService.ValidateTokenPasswordRecovery(token);
        }

        [AllowAnonymous]
        [HttpPost("ResetPassword")]
        public async Task<ActionResult<bool>> ResetPassword(ResetPassword request)
        {
            if (!ModelState.IsValid)
                return BadRequest(ModelState);

            return await _authService.ResetPassword(request);
        }

        [HttpGet("GetUsers")]
        public async Task<ActionResult<AuthResponse>> GetUsers([FromQuery] string? UserId)
        {
            return Ok(await _authService.GetUsers(UserId));
        }

    }
}
