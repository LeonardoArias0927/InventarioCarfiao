using Finanzauto.Plaza.Application.Features.Shared.Queries;
using Finanzauto.Plaza.Application.Features.Shared.VMs;

using MediatR;

namespace Finanzauto.Plaza.Application.Features.HistoryLogs.Querys.UnifiedHistoryLogsPaginated
{
    /// <summary>
    /// Histórico de gestión unificado: P.HistoryLogs (Plaza) + audit-logs de London.
    /// </summary>
    public class GetUnifiedHistoryLogsByVehicleQuery : PaginationBaseQuery, IRequest<PaginationVM<UnifiedHistoryLogVm>>
    {
        public Guid? VehicleId { get; set; }
        public string? LicensePlate { get; set; }
    }
}
