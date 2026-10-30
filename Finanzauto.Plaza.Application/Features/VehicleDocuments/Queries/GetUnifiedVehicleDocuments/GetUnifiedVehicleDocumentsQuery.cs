using Finanzauto.Plaza.Application.Features.Shared.VMs;

using MediatR;

namespace Finanzauto.Plaza.Application.Features.VehicleDocuments.Queries.GetUnifiedVehicleDocuments
{
    public class GetUnifiedVehicleDocumentsQuery : IRequest<List<UnifiedVehicleDocumentVm>>
    {
        public Guid VehicleId { get; set; }
        public string? Concept { get; set; }
    }
}
