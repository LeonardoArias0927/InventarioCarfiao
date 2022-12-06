using Finanzauto.Plaza.Domain.Common;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Finanzauto.Plaza.Domain
{
    public class Request : BaseDomainModel
    {
        public Guid VehicleId { get; set; } 
        public int StatusVehicleId { get; set; }
        public DateTime? ScheduledDate { get; set; }
        public int TypeRequestId { get; set; }
        public Guid ProviderId { get; set; }
        public string? Location { get; set; }
        public int? TypeVisitId { get; set; }
        public virtual TypeRequest TypeRequest { get; set; }
        public virtual StatusVehicle StatusVehicle { get; set; }
        public virtual Vehicle Vehicle { get; set; }
        public virtual TypeVisit TypeVisit { get; set; }
    }
}
