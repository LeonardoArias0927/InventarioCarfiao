using Finanzauto.Plaza.Domain.Common;

namespace Finanzauto.Plaza.Domain
{
    public class HistoryLog : BaseDomainModel
    {
        public DateTime? Date { get; set; }
        public string? OrderNumber { get; set; }
        public decimal? Value { get; set; }
        public string? Description { get; set; }
        public string? Supplier { get; set; }
        public Guid? UserId { get; set; }
        public string? LicensePlate { get; set; }
        public Guid? VehicleId { get; set; }
        public virtual Vehicle? Vehicle { get; set; }
    }
}
