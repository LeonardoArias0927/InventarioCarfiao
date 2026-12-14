using MediatR;

namespace Finanzauto.Plaza.Application.Features.VehicleDocuments.Alfresco.Queries.GetVehicleDocumentUrlAlfresco
{
    public class GetVehicleDocumentUrlAlfrescoQuery : IRequest<string>
    {
        public int Id { get; set; }
        public int ExpiryInSeconds { get; set; } = 3600;
    }
}
