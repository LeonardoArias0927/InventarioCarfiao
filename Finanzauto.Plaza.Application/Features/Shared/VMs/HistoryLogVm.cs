namespace Finanzauto.Plaza.Application.Features.Shared.VMs
{
    public class HistoryLogVm
    {
        public DateTime? Date { get; set; }
        public string? OrderNumber { get; set; }
        public decimal? Value { get; set; }
        public string? Description { get; set; }
        public string? Supplier { get; set; }
        public string? LicensePlate { get; set; }
        public Guid? VehicleId { get; set; }
    }
}
