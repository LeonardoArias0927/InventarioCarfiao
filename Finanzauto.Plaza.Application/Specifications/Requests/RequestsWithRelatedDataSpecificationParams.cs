namespace Finanzauto.Plaza.Application.Specifications.Requests
{
    public class RequestsWithRelatedDataSpecificationParams : SpecificationParams
    {
        public Guid? ProviderId { get; set; }
        public int? StatusId { get; set; }
        public int TypeRequestId { get; set; }
        public string? LicencePlate { get; set; }
        public bool PagingEnable { get; set; } = true;
    }
}
