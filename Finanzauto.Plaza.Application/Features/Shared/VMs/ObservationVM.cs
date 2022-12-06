using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Finanzauto.Plaza.Application.Features.Shared.VMs
{
    public class ObservationVM
    {
        public decimal Value { get; set; }
        public int TypeObservationId { get; set; }
        public int StatusVehicleId { get; set; }
        public int DetalRequestId { get; set; }
    }
}
