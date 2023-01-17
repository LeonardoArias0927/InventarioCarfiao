using Finanzauto.Plaza.Domain.Common;

namespace Finanzauto.Plaza.Domain
{
    public class Request : BaseDomainModel
    {
        public Guid VehicleId { get; set; } 
        public int StatusVehicleId { get; set; }
        public int StatusRequestId { get; set; }
        public DateTime? ScheduledDate { get; set; }
        public string? ScheduledDescription { get; set; }
        public int TypeRequestId { get; set; }
        public string? ProviderId { get; set; }
        public string? Location { get; set; }
        public int? TypeVisitId { get; set; }
        public decimal? IVA { get; set; }
        public decimal? Subtotal { get; set; }
        public decimal? Total { get; set; }
        public virtual TypeRequest TypeRequest { get; set; }
        public virtual StatusVehicle StatusVehicle { get; set; }
        public virtual Vehicle Vehicle { get; set; }
        public virtual TypeVisit TypeVisit { get; set; }

    }
}
