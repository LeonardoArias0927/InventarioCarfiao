using Finanzauto.Plaza.Application.Features.Configurations.Queries.GetConfigurationByKey;
using Finanzauto.Plaza.Application.Features.Shared.VMs;
using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace Finanzauto.Plaza.API.Controllers
{
    [Authorize]
    [ApiController]
    [Route("api/[Controller]")]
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

            // Las claves de APIs externas no se entregan a ningún usuario. Se compara la Key guardada y no la pedida:
            // la collation de SQL puede igualar variantes que StartsWith no detectaría
            if (configurationVM.Key.StartsWith("ExternalApis:", StringComparison.OrdinalIgnoreCase))
                return NotFound();

            return configurationVM;
        }

    }
}
