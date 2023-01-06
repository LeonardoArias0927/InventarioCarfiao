
using Finanzauto.Plaza.Application.Features.Shared.VMs;
using MediatR;

namespace Finanzauto.Plaza.Application.Features.TypeTransmissions.Queries.GetAllTypeTransmissionsQuery
{
    public class GetAllTypeTransmissionsQuery : IRequest<List<TypeTransmissionVM>>
    {
        public int? StatusVehicleId { get; set; }
    }
}
