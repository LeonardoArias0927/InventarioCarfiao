using Finanzauto.Plaza.Application.Features.HistoryLogs.Querys.HistoryLogsCountByMonth;
using Finanzauto.Plaza.Application.Features.Vehicles.Queries.GetVehiclesCountByStatus;

using MediatR;

using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace Finanzauto.Plaza.API.Controllers
{
    /// <summary>
    /// Expone el reporte estadistico del dashboard por HTTP para consumo por polling,
    /// alternativa al push del hub de SignalR "dashboardUpdated".
    /// </summary>
    [Authorize]
    [ApiController]
    [Route("api/[Controller]")]
    public class DashboardController : ControllerBase
    {
        private readonly IMediator _mediator;

        public DashboardController(IMediator mediator)
        {
            _mediator = mediator;
        }

        [HttpGet]
        public async Task<IActionResult> GetDashboard()
        {
            var payload = new
            {
                vehiclesByStatus = await _mediator.Send(new GetVehiclesCountByStatusQuery()),
                historyByMonth = await _mediator.Send(new GetHistoryLogsCountByMonthQuery())
            };

            return Ok(payload);
        }
    }
}
