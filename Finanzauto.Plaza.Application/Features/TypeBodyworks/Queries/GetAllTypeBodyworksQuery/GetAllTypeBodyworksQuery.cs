
using Finanzauto.Plaza.Application.Features.Shared.VMs;
using MediatR;

namespace Finanzauto.Plaza.Application.Features.TypeBodyworks.Queries.GetAllTypeBodyworksQuery
{
    public class GetAllTypeBodyworksQuery : IRequest<List<TypeBodyworkVM>>
    {
        public int? StatusVehicleId { get; set; }
    }
}
