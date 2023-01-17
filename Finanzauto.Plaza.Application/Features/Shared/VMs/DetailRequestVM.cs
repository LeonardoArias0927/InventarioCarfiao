namespace Finanzauto.Plaza.Application.Features.Shared.VMs
{
    public class DetailRequestVM
    {
        public int Id { get; set; }
        public int RequestId { get; set; }
        public int? TypeEstimateId { get; set; }
        public string? TypeEstimate { get; set; }
        public string Description { get; set; }
        public decimal? Value { get; set; }
        public bool? Acepted { get; set; }
        public DateTime? CreatedDate { get; set; }
        public List<ObservationVM>? Observations { get; set; }
        public List<ImageVM>? Images { get; set; }
    }
}
