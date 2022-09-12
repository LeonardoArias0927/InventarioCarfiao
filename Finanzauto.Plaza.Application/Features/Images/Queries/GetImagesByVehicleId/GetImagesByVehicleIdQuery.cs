using Finanzauto.Plaza.Application.Features.Shared.VMs;
using MediatR;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Finanzauto.Plaza.Application.Features.Images.Queries.GetImagesByVehicleId
{
    public class GetImagesByVehicleIdQuery : IRequest<List<ImageVM>>
    {
        public Guid VehicleId { get; set; }

        public GetImagesByVehicleIdQuery(Guid id)
        {
            VehicleId = id == Guid.Empty ? throw new ArgumentNullException(nameof(id)) : id;
        }
    }
}
