using Finanzauto.Plaza.Application.Features.Shared.VMs;
using MediatR;

namespace Finanzauto.Plaza.Application.Features.Colserautos.Queries.GetColserautosByVehicleId
{
    public class GetColserautosByVehicleIdQuery : IRequest<List<ColserautoVehicleResponseVM>>
    {
        public Guid VehicleId { get; set; }

        public GetColserautosByVehicleIdQuery(Guid id)
        {
            VehicleId = id == Guid.Empty ? throw new ArgumentNullException(nameof(id)) : id;
        }
    }
}
