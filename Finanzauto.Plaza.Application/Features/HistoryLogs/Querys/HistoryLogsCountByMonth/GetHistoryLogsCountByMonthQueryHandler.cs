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
            var lastCompradoDates = await _unitOfWork.Set<HistoryLog>()
                .AsNoTracking()
                .Where(_ => _.VehicleId != null
                    && _.CreatedDate != null
                    && _.Description.StartsWith("Cambio de estado del vehículo a")
                    && _.Description.Contains("omprad"))
                .GroupBy(_ => _.VehicleId)
                .Select(_ => _.Max(h => h.CreatedDate))
                .ToListAsync(cancellationToken);

            var currentYear = DateTime.Now.Year;
            var countByMonth = lastCompradoDates
                .Where(d => d!.Value.Year == currentYear)
                .GroupBy(d => d!.Value.Month)
                .ToDictionary(g => g.Key, g => g.Count());

            return Enumerable.Range(1, 12)
                .Select(month => new HistoryLogMonthCountVm
                {
                    Count = countByMonth.TryGetValue(month, out var count) ? count : 0,
                    MonthNumber = month,
                    Month = new DateTime(currentYear, month, 1).ToString("MMMM", Culture)
                })
                .ToList();
        }
    }
}
