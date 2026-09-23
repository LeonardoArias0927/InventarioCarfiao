using Finanzauto.Plaza.Application.Contracts.Persistence;
using Finanzauto.Plaza.Application.Features.Shared.VMs;
using Finanzauto.Plaza.Domain;

using MediatR;

using Microsoft.EntityFrameworkCore;

using System.Globalization;

namespace Finanzauto.Plaza.Application.Features.HistoryLogs.Querys.HistoryLogsCountByMonth
{
    public class GetHistoryLogsCountByMonthQueryHandler : IRequestHandler<GetHistoryLogsCountByMonthQuery, List<HistoryLogMonthCountVm>>
    {
        private static readonly CultureInfo Culture = new("es-CO");
        private readonly IUnitOfWork _unitOfWork;

        public GetHistoryLogsCountByMonthQueryHandler(IUnitOfWork unitOfWork)
        {
            _unitOfWork = unitOfWork;
        }

        public async Task<List<HistoryLogMonthCountVm>> Handle(GetHistoryLogsCountByMonthQuery request, CancellationToken cancellationToken)
        {
            var grouped = await _unitOfWork.Set<HistoryLog>()
                .AsNoTracking()
                .Where(_ => _.CreatedDate != null)
                .GroupBy(_ => _.CreatedDate!.Value.Month)
                .Select(_ => new { MonthNumber = _.Key, Count = _.Count() })
                .OrderBy(_ => _.MonthNumber)
                .ToListAsync(cancellationToken);

            return grouped
                .Select(_ => new HistoryLogMonthCountVm
                {
                    Count = _.Count,
                    MonthNumber = _.MonthNumber,
                    Month = new DateTime(2000, _.MonthNumber, 1).ToString("MMMM", Culture)
                })
                .ToList();
        }
    }
}
