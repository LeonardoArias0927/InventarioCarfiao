using Finanzauto.Plaza.Application.Features.Shared.VMs;

using MediatR;

namespace Finanzauto.Plaza.Application.Features.VehicleDocuments.Alfresco.Queries.GetVehicleDocumentsAlfresco
{
    public class GetVehicleDocumentsAlfrescoQuery : IRequest<List<VehicleDocumentVm>>
    {
        public Guid VehicleId { get; set; }
    }
}
