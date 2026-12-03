using Finanzauto.Plaza.API.Filters;
using Finanzauto.Plaza.Application.Exceptions;
using Finanzauto.Plaza.Application.Features.Shared.VMs;
using Finanzauto.Plaza.Application.Features.VehicleFeatures.Common.UpdateVehicleFeature;
using Finanzauto.Plaza.Application.Features.VehicleFeatures.Queries.GetAllVehicleFeaturesQuery;
using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace Finanzauto.Plaza.API.Controllers
{
    [Authorize]
    [Route("api/[controller]")]
    [ApiController]
    public class FeatureController : Controller
    {
        private readonly IMediator _mediator;

        public FeatureController(IMediator mediator)
        {
            _mediator = mediator;
        }

        [HttpGet]
        [AllowAnonymous]
        [ApiKey]
        public async Task<ActionResult<List<FeatureVM>>> GetAllVehicleFeatures()
        {
            var VehicleFeatures = await _mediator.Send(new GetAllVehicleFeaturesQuery());
            return Ok(VehicleFeatures);
        }

        [HttpPost("UpdateVehicleFeature")]
        public async Task<ActionResult<int>> UpdateVehicleFeature([FromBody] UpdateVehicleFeatureCommand command)
        {
            return await _mediator.Send(command);
        }
    }
}
