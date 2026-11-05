using Finanzauto.Plaza.Application.Features.Shared.Queries;
using Finanzauto.Plaza.Application.Features.Shared.VMs;

using MediatR;

namespace Finanzauto.Plaza.Application.Features.VehicleDocuments.Queries.GetUnifiedVehicleDocuments
{
    public class GetUnifiedVehicleDocumentsQuery : PaginationBaseQuery, IRequest<PaginationVM<UnifiedVehicleDocumentVm>>
    {
        public Guid VehicleId { get; set; }
        public string? Concept { get; set; }
        public string? Source { get; set; }
        public DateTime? DateFrom { get; set; }
        public DateTime? DateTo { get; set; }
    }
}
