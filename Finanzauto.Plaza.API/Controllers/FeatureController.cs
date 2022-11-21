using Finanzauto.Plaza.Application.Exceptions;
using Finanzauto.Plaza.Application.Features.Configurations.Queries.GetConfigurationByKey;
using Finanzauto.Plaza.Application.Features.Shared.VMs;
using Finanzauto.Plaza.Application.Features.VehicleFeatures.Common.UpdateVehicleFeature;
using Finanzauto.Plaza.Application.Features.VehicleFeatures.Queries.GetAllVehicleFeaturesQuery;
using Finanzauto.Plaza.Application.Features.Vehicles.Commands.UpdateVehicle;
using Finanzauto.Plaza.Application.Features.Vehicles.Queries.GetVehicleById;
using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace Finanzauto.Plaza.API.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class FeatureController : Controller
    {
        private readonly IMediator _mediator;
        private readonly string _apiKey;

        public FeatureController(IMediator mediator)
        {
            _mediator = mediator;
            _apiKey = _mediator.Send(new GetConfigurationByKeyQuery("ApiKey")).Result.Value;
        }

        [HttpGet]
        public async Task<ActionResult<List<FeatureVM>>> GetAllVehicleFeatures([FromHeader] string apiKey)
        {
            if (_apiKey != apiKey)
                throw new BadRequestException("apikey no valida.");
            var VehicleFeatures = await _mediator.Send(new GetAllVehicleFeaturesQuery());
            return Ok(VehicleFeatures);
        }

#if !DEBUG
        [Authorize(Roles = "Administrator,Operator")]
#endif
        [HttpPost("UpdateVehicleFeature")]
        public async Task<ActionResult<int>> UpdateVehicleFeature([FromBody] UpdateVehicleFeatureCommand command)
        {
            return await _mediator.Send(command);
        }
    }
}
