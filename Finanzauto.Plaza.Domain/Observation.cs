using Finanzauto.Plaza.Domain.Common;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Finanzauto.Plaza.Domain
{
    public class Observation : BaseDomainModel
    {
        public decimal Value { get; set; }   
        public int TypeObservationId { get; set; }
        public int StatusVehicleId { get; set; }
        public int DetalRequestId { get; set; }
        public virtual TypeObservation TypeObservation { get; set; }
        public virtual StatusVehicle StatusVehicle { get; set; }
        public virtual DetailRequest DetailRequest { get; set; }

    }
}
