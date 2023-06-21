using MediatR;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Finanzauto.Plaza.Application.Features.Vehicles.Commands.UpdateVehicleStatus
{
    public class UpdateVehicleStatusCommand : IRequest<Guid>
    {
        public Guid VehicleId { get; set; }
        public int StatusVehicleId { get; set; }
        public string? Url360 { get; set; }
        public string? UrlMainImg { get; set; } 
    }
}
