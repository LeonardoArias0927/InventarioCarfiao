
using Finanzauto.Plaza.Application.Features.Shared.VMs;
using MediatR;

namespace Finanzauto.Plaza.Application.Features.TypeFuels.Queries.GetAllTypeFuelsQuery
{
    public class GetAllTypeFuelsQuery : IRequest<List<TypeFuelVM>>
    {
        public int? StatusVehicleId { get; set; }
    }
}
