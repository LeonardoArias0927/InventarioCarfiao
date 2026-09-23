using Finanzauto.Plaza.API.Hubs;
using Finanzauto.Plaza.Application.Contracts.Services;
using Finanzauto.Plaza.Application.Features.HistoryLogs.Querys.HistoryLogsCountByMonth;
using Finanzauto.Plaza.Application.Features.Vehicles.Queries.GetVehiclesCountByStatus;

using MediatR;

using Microsoft.AspNetCore.SignalR;

namespace Finanzauto.Plaza.API.Services
{
    public class DashboardNotifier : IDashboardNotifier
    {
        private readonly IHubContext<DashboardHub> _hubContext;
        private readonly ISender _sender;
        private readonly ILogger<DashboardNotifier> _logger;

        public DashboardNotifier(IHubContext<DashboardHub> hubContext, ISender sender, ILogger<DashboardNotifier> logger)
        {
            _hubContext = hubContext;
            _sender = sender;
            _logger = logger;
        }

        public async Task NotifyDashboardUpdated(CancellationToken cancellationToken = default)
        {
            try
            {
                var payload = new
                {
                    vehiclesByStatus = await _sender.Send(new GetVehiclesCountByStatusQuery(), cancellationToken),
                    historyByMonth = await _sender.Send(new GetHistoryLogsCountByMonthQuery(), cancellationToken)
                };

                await _hubContext.Clients.All.SendAsync("dashboardUpdated", payload, cancellationToken);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error enviando actualización del dashboard por SignalR");
            }
        }
    }
}
