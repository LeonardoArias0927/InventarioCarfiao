using Finanzauto.Plaza.API.Filters;
using Finanzauto.Plaza.Application.Exceptions;
using Finanzauto.Plaza.Application.Features.Colserautos.Command.CreateColserauto;
using Finanzauto.Plaza.Application.Features.Colserautos.Command.CreateColserautoVehicle;
using Finanzauto.Plaza.Application.Features.Colserautos.Command.UpdateColserauto;
using Finanzauto.Plaza.Application.Features.Colserautos.Command.UpdateColserautoVehicle;
using Finanzauto.Plaza.Application.Features.Colserautos.Queries.GetAllColserautosQuery;
using Finanzauto.Plaza.Application.Features.Colserautos.Queries.GetColserautosByVehicleId;
using Finanzauto.Plaza.Application.Features.Shared.VMs;
using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace Finanzauto.Plaza.API.Controllers
{
    [Authorize]
    [Route("api/[controller]")]
    [ApiController]
    public class ColserautoController : Controller
    {
        private readonly IMediator _mediator;

        public ColserautoController(IMediator mediator)
        {
            _mediator = mediator;
        }

        [HttpGet("GetAllColserautos")]
        [AllowAnonymous]
        [ApiKey]
        public async Task<ActionResult<List<ColserautoVM>>> GetAllColserautos()
        {
            var colserauto = await _mediator.Send(new GetAllColserautosQuery());
            return Ok(colserauto);
        }

        [HttpGet("GetColserautosByVehicleId")]
        [AllowAnonymous]
        [ApiKey]
        public async Task<ActionResult<List<ColserautoVehicleResponseVM>>> GetColserautosByVehicleId(Guid VehicleId)
        {
            var colserauto = await _mediator.Send(new GetColserautosByVehicleIdQuery(VehicleId));

            return Ok(colserauto);
        }

        [HttpPost("CreateColserauto")]
        public async Task<ActionResult<string>> CreateColserauto([FromBody] CreateColserautoCommand command)
        {
            return await _mediator.Send(command);
        }

        [HttpPost("UpdateColserauto")]
        public async Task<ActionResult<string>> UpdateColserauto([FromBody] UpdateColserautoCommand command)
        {
            return await _mediator.Send(command);
        }

        [HttpPost("CreateColserautoVehicle")]
        public async Task<ActionResult<string>> CreateColserautoVehicle([FromBody] CreateColserautoVehicleCommand command)
        {
            return await _mediator.Send(command);
        }

        [HttpPost("UpdateColserautoVehicle")]
        public async Task<ActionResult<string>> UpdateColserautoVehicle([FromBody] UpdateColserautoVehicleCommand command)
        {
            return await _mediator.Send(command);
        }
    }
}
