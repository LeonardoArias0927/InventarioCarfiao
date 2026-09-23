using Finanzauto.Plaza.Application.Features.HistoryLogs.Querys.HistoryLogsCountByMonth;
using Finanzauto.Plaza.Application.Features.Vehicles.Queries.GetVehiclesCountByStatus;

using MediatR;

using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.SignalR;

namespace Finanzauto.Plaza.API.Hubs
{
    [Authorize]
    public class DashboardHub : Hub
    {
        private readonly ISender _sender;

        public DashboardHub(ISender sender)
        {
            _sender = sender;
        }

        public override async Task OnConnectedAsync()
        {
            var payload = new
            {
                vehiclesByStatus = await _sender.Send(new GetVehiclesCountByStatusQuery()),
                historyByMonth = await _sender.Send(new GetHistoryLogsCountByMonthQuery())
            };

            await Clients.Caller.SendAsync("dashboardUpdated", payload);

            await base.OnConnectedAsync();
        }
    }
}
