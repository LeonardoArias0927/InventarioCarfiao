using Finanzauto.Plaza.Application.Features.Shared.VMs;
using MediatR;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Finanzauto.Plaza.Application.Features.Requests.Queries.GetStatusRequestGPS
{
    public class GetStatusRequestGPSQuery : IRequest<StatusVehicleVM>
    {
        public Guid VehicleId { get; set; }

      
    }
}
