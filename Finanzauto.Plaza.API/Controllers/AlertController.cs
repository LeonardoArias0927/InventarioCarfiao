using Finanzauto.Plaza.Application.Exceptions;
using Finanzauto.Plaza.Application.Features.Alerts.Queries.GetModuleAlertsByRoleQuery;
using Finanzauto.Plaza.Application.Features.Configurations.Queries.GetConfigurationByKey;
using Finanzauto.Plaza.Application.Features.Shared.VMs;
using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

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
        private readonly string _apiKey;
        public AlertController(IMediator mediator)
        {
            _mediator = mediator;
            _apiKey = _mediator.Send(new GetConfigurationByKeyQuery("ApiKey")).Result.Value;
        }

        [HttpGet("GetModuleAlertsByRole/{RoleId}")]
        public async Task<ActionResult<List<TypeRequestAlertVM>>> GetModuleAlertsByRole([FromHeader] string apiKey, string RoleId)
        {
            if (_apiKey != apiKey)
                throw new BadRequestException("apikey no valida.");

            var typeAlerts = await _mediator.Send(new GetModuleAlertsByRoleQuery(RoleId));
            return Ok(typeAlerts);
        }

    }
}
