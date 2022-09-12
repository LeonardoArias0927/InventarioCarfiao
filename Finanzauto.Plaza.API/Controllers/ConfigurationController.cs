using Finanzauto.Plaza.Application.Features.Configurations.Queries.GetConfigurationByKey;
using Finanzauto.Plaza.Application.Features.Shared.VMs;
using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace Finanzauto.Plaza.API.Controllers
{
    [ApiController]
    [Route("api/[Controller]")]
#if !DEBUG
        [Authorize(Roles = "Administrator,Operator")]
#endif
    public class ConfigurationController : ControllerBase
    {
        private readonly IMediator _mediator;

        public ConfigurationController(IMediator mediator)
        {
            _mediator = mediator;
        }

        [HttpGet("{key}")]
        public async Task<ActionResult<ConfigurationVM>> GetConfigurationByKey(string key)
        {
            var configurationVM = await _mediator.Send(new GetConfigurationByKeyQuery(key));
            return configurationVM;
        }

    }
}
