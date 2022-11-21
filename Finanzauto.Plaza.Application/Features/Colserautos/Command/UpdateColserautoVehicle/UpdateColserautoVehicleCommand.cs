using Finanzauto.Plaza.Application.Features.Shared.VMs;
using MediatR;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Finanzauto.Plaza.Application.Features.Colserautos.Command.UpdateColserautoVehicle
{
    public class UpdateColserautoVehicleCommand : IRequest<string>
    {
        public IReadOnlyList<ColserautoVehicleVM> colserautoVehicles { get; set; }
    }
}
