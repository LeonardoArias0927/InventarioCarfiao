using Finanzauto.Plaza.Application.Features.HistoryLogs.Commands.Create;
using Finanzauto.Plaza.Application.Features.HistoryLogs.Querys.HistoryLogsPaginated;
using Finanzauto.Plaza.Application.Features.HistoryLogs.Querys.UnifiedHistoryLogsPaginated;

using MediatR;

using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace Finanzauto.Plaza.API.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    [Authorize]
    public class HistoryLogController : ControllerBase
    {
        private readonly ISender _sender;

        public HistoryLogController(ISender sender)
        {
            _sender = sender;
        }

        [HttpPost]
        public async Task<ActionResult> CreateHistoryLog([FromBody] CreateHistoryLogCommand command, CancellationToken cancellationToken)
        {
            await _sender.Send(command, cancellationToken);

            return Ok();
        }

        [HttpGet]
        public async Task<ActionResult> GetHistoryLogs(
            [FromQuery] int pageIndex,
            [FromQuery] int pageSize,
            [FromQuery] Guid? vehicleId,
            [FromQuery] string? licensePlate
        ) => Ok(await _sender.Send(new GetHistoryLogsByVehicleQuery()
        {
            PageIndex = pageIndex > 0 ? pageIndex : 1,
            PageSize = pageSize > 0 ? pageSize : 10,
            LicensePlate = licensePlate,
            VehicleId = vehicleId
        }));

        [HttpGet("unified")]
        public async Task<ActionResult> GetUnifiedHistoryLogs(
            [FromQuery] int pageIndex,
            [FromQuery] int pageSize,
            [FromQuery] Guid? vehicleId,
            [FromQuery] string? licensePlate
        ) => Ok(await _sender.Send(new GetUnifiedHistoryLogsByVehicleQuery()
        {
            PageIndex = pageIndex > 0 ? pageIndex : 1,
            PageSize = pageSize > 0 ? pageSize : 10,
            LicensePlate = licensePlate,
            VehicleId = vehicleId
        }));
    }
}
