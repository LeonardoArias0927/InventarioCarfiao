using Finanzauto.Plaza.Application.Features.Shared.VMs;
using MediatR;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Finanzauto.Plaza.Application.Features.Colserautos.Queries.GetColserautosByVehicleId
{
    public class GetColserautosByVehicleIdQuery : IRequest<List<ColserautoVehicleVM>>
    {
        public Guid VehicleId { get; set; }

        public GetColserautosByVehicleIdQuery(Guid id)
        {
            VehicleId = id == Guid.Empty ? throw new ArgumentNullException(nameof(id)) : id;
        }
    }
}
