using MediatR;

namespace Finanzauto.Plaza.Application.Features.VehicleDocuments.Queries.GetVehicleDocumentFile
{
    public class GetVehicleDocumentFileQuery : IRequest<(Stream file, string mimeType, string fileName)>
    {
        public int Id { get; set; }
    }
}
