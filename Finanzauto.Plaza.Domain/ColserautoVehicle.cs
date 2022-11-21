using Finanzauto.Plaza.Domain.Common;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Finanzauto.Plaza.Domain
{
    public class ColserautoVehicle : BaseDomainModel
    {
        public int ColserautoId { get; set; }
        public Guid VehicleId { get; set; }

        [StringLength(250)]
        public string? StringValue { get; set; }
        public bool? BoolValue { get; set; }
        public decimal? NumericValue { get; set; }
        public virtual Vehicle Vehicle { get; set; }
        public virtual Colserauto Colserauto { get; set; }

    }
}
