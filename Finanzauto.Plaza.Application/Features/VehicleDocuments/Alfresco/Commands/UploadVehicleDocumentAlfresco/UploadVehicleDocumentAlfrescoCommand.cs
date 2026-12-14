using Finanzauto.Plaza.Application.Features.Shared.VMs;

using MediatR;

using Microsoft.AspNetCore.Http;

namespace Finanzauto.Plaza.Application.Features.VehicleDocuments.Alfresco.Commands.UploadVehicleDocumentAlfresco
{
    public class UploadVehicleDocumentAlfrescoCommand : IRequest<VehicleDocumentVm>
    {
        public Guid VehicleId { get; set; }
        public IFormFile? File { get; set; }
        public string? Concept { get; set; }
    }
}
