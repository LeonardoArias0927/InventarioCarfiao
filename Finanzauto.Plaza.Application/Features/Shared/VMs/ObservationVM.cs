namespace Finanzauto.Plaza.Application.Features.Shared.VMs
{
    public class ObservationVM
    {
        public int Id { get; set; }
        public string? Value { get; set; }
        public int? StatusVehicleId { get; set; }
        public string? Status { get; set; }
        public int DetailRequestId { get; set; }
        public DateTime? CreatedDate { get; set; }
    }
}
