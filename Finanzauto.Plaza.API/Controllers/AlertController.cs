using Finanzauto.Plaza.API.Filters;
using Finanzauto.Plaza.Application.Exceptions;
using Finanzauto.Plaza.Application.Features.Alerts.Queries.GetModuleAlertsByRoleQuery;
using Finanzauto.Plaza.Application.Features.Requests.Command.UpdateRequest;
using Finanzauto.Plaza.Application.Features.Shared.VMs;
using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Primitives;

namespace Finanzauto.Plaza.API.Controllers
{
#if !DEBUG
        [Authorize]
#endif
    [ApiController]
    [Route("api/[Controller]")]
    public class AlertController : Controller
    {
        private readonly IMediator _mediator;
        public AlertController(IMediator mediator)
        {
            _mediator = mediator;
        }

        [HttpGet("GetAlertsByUser/{UserAddresseeId}")]
        [ApiKey]
        public async Task<ActionResult<List<ModuleAlertVM>>> GetAlertsByUser(string UserAddresseeId)
        {
            //if (Request.Headers.TryGetValue("Authorization", out StringValues authToken))
            //{
            //    string authHeader = authToken.First();
            //    string encodedUsernamePassword = authHeader.Substring("Basic ".Length).Trim();
            //}
            //else
            //{
            //    return BadRequest("Missing Authorization Header.");
            //}

            var typeAlerts = await _mediator.Send(new GetAlertsByUserIdQuery(UserAddresseeId));
            return Ok(typeAlerts);
        }

    }
}
