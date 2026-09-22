using Finanzauto.Plaza.Application.Features.Shared.Queries;
using Finanzauto.Plaza.Application.Features.Shared.VMs;

using MediatR;

namespace Finanzauto.Plaza.Application.Features.HistoryLogs.Querys.HistoryLogsPaginated
{
    public class GetHistoryLogsByVehicleQuery : PaginationBaseQuery, IRequest<PaginationVM<HistoryLogVm>>
    {
        public Guid? VehicleId { get; set; }
        public string? LicensePlate { get; set; }
    }
}
