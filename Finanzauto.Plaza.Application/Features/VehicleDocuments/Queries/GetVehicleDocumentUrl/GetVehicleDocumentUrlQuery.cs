using MediatR;

namespace Finanzauto.Plaza.Application.Features.VehicleDocuments.Queries.GetVehicleDocumentUrl
{
    public class GetVehicleDocumentUrlQuery : IRequest<string>
    {
        public int Id { get; set; }
        public int ExpiryInSeconds { get; set; } = 3600;
    }
}
