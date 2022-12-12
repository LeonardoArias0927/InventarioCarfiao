using Finanzauto.Plaza.Application.Exceptions;
using Finanzauto.Plaza.Application.Features.Colserautos.Command.CreateColserauto;
using Finanzauto.Plaza.Application.Features.Colserautos.Command.CreateColserautoVehicle;
using Finanzauto.Plaza.Application.Features.Colserautos.Command.UpdateColserauto;
using Finanzauto.Plaza.Application.Features.Colserautos.Command.UpdateColserautoVehicle;
using Finanzauto.Plaza.Application.Features.Colserautos.Queries.GetAllColserautosQuery;
using Finanzauto.Plaza.Application.Features.Colserautos.Queries.GetColserautosByVehicleId;
using Finanzauto.Plaza.Application.Features.Configurations.Queries.GetConfigurationByKey;
using Finanzauto.Plaza.Application.Features.Shared.VMs;
using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace Finanzauto.Plaza.API.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class ColserautoController : Controller
    {
        private readonly IMediator _mediator;
        private readonly string _apiKey;

        public ColserautoController(IMediator mediator)
        {
            _mediator = mediator;
            _apiKey = _mediator.Send(new GetConfigurationByKeyQuery("ApiKey")).Result.Value;
        }

        [HttpGet("GetAllColserautos")]
        public async Task<ActionResult<List<ColserautoVM>>> GetAllColserautos([FromHeader] string apiKey)
        {
            if (_apiKey != apiKey)
                throw new BadRequestException("apikey no valida.");
            var colserauto = await _mediator.Send(new GetAllColserautosQuery());
            return Ok(colserauto);
        }

        [HttpGet("GetColserautosByVehicleId")]
        public async Task<ActionResult<List<ColserautoVehicleResponseVM>>> GetColserautosByVehicleId([FromHeader] string apiKey, Guid VehicleId)
        {
            if (_apiKey != apiKey)
                throw new BadRequestException("apikey no valida.");
            var colserauto = await _mediator.Send(new GetColserautosByVehicleIdQuery(VehicleId));

            return Ok(colserauto);
        }

#if !DEBUG
        [Authorize(Roles = "Administrator,Provider")]
#endif
        [HttpPost("CreateColserauto")]
        public async Task<ActionResult<string>> CreateColserauto([FromBody] CreateColserautoCommand command)
        {
            return await _mediator.Send(command);
        }

#if !DEBUG
        [Authorize(Roles = "Administrator,Provider")]
#endif
        [HttpPost("UpdateColserauto")]
        public async Task<ActionResult<string>> UpdateColserauto([FromBody] UpdateColserautoCommand command)
        {
            return await _mediator.Send(command);
        }

#if !DEBUG
        [Authorize(Roles = "Administrator,Provider")]
#endif
        [HttpPost("CreateColserautoVehicle")]
        public async Task<ActionResult<string>> CreateColserautoVehicle([FromBody] CreateColserautoVehicleCommand command)
        {
            return await _mediator.Send(command);
        }

#if !DEBUG
        [Authorize(Roles = "Administrator,Provider")]
#endif
        [HttpPost("UpdateColserautoVehicle")]
        public async Task<ActionResult<string>> UpdateColserautoVehicle([FromBody] UpdateColserautoVehicleCommand command)
        {
            return await _mediator.Send(command);
        }
    }
}
