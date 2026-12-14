using MediatR;

namespace Finanzauto.Plaza.Application.Features.VehicleDocuments.Alfresco.Queries.GetVehicleDocumentFileAlfresco
{
    public class GetVehicleDocumentFileAlfrescoQuery : IRequest<(Stream file, string mimeType, string fileName)>
    {
        public int Id { get; set; }
    }
}
