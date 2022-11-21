using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Finanzauto.Plaza.Application.Features.Shared.VMs
{
    public class ColserautoVehicleVM
    {
        public int ColserautoId { get; set; }
        public Guid VehicleId { get; set; }

        [StringLength(250)]
        public string? StringValue { get; set; }
        public bool? BoolValue { get; set; }
        public decimal? NumericValue { get; set; }
    }
}
