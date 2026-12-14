namespace Finanzauto.Plaza.Application.Features.Shared.VMs
{
    public class VehicleDocumentVm
    {
        public int Id { get; set; }
        public Guid VehicleId { get; set; }
        public string? ObjectKey { get; set; }
        public string? FileName { get; set; }
        public string? OriginalName { get; set; }
        public string? ContentType { get; set; }
        public long? Size { get; set; }
        public string? Concept { get; set; }
        public Guid? NodeId { get; set; }
        public DateTime? CreatedDate { get; set; }
    }
}
