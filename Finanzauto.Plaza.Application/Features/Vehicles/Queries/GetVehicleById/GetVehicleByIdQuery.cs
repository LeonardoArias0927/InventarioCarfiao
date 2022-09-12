using Finanzauto.Plaza.Application.Features.Shared.VMs;
using MediatR;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Finanzauto.Plaza.Application.Features.Vehicles.Queries.GetVehicleById
{
    public class GetVehicleByIdQuery : IRequest<VehicleVM>
    {
        public Guid Id { get; set; }

        public GetVehicleByIdQuery(Guid id)
        {
            Id = id == Guid.Empty ? throw new ArgumentNullException(nameof(id)) : id;
        }
    }
}
