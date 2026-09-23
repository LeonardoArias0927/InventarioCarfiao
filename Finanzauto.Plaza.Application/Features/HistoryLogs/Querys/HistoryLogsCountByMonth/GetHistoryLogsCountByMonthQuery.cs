using Finanzauto.Plaza.Application.Features.Shared.VMs;

using MediatR;

namespace Finanzauto.Plaza.Application.Features.HistoryLogs.Querys.HistoryLogsCountByMonth
{
    public class GetHistoryLogsCountByMonthQuery : IRequest<List<HistoryLogMonthCountVm>>
    {
    }
}
