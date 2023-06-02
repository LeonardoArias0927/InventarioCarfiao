using Finanzauto.Plaza.Application.Features.Shared.VMs;
using MediatR;

namespace Finanzauto.Plaza.Application.Features.Vehicles.Queries.GetVehicleRequestTotal
{
    public class GetVehicleRequestTotalQuery : IRequest<ValueVM>
    {
        public Guid VehicleId { get; set; }

        public GetVehicleRequestTotalQuery(Guid id)
        {
            VehicleId = id == Guid.Empty ? throw new ArgumentNullException(nameof(id)) : id;
        }
    }
}
