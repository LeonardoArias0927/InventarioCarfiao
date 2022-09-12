using Finanzauto.Plaza.Application.Features.Shared.VMs;
using MediatR;

namespace Finanzauto.Plaza.Application.Features.Vehicles.Queries.GetAllVehiclesQuery
{
    public class GetAllVehiclesQuery : IRequest<List<VehicleVM>>
    {

    }
}
