using Finanzauto.Plaza.Application.Features.Shared.VMs;

using MediatR;

namespace Finanzauto.Plaza.Application.Features.Vehicles.Queries.GetVehiclesCountByStatus
{
    public class GetVehiclesCountByStatusQuery : IRequest<List<VehicleStatusCountVm>>
    {
    }
}
