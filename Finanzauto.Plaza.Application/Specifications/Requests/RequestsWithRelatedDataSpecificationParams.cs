namespace Finanzauto.Plaza.Application.Specifications.Requests
{
    public class RequestsWithRelatedDataSpecificationParams : SpecificationParams
    {
        public int? RequestId { get; set; }
        public string? ProviderId { get; set; }
        public int? StatusId { get; set; }
        public int? TypeRequestId { get; set; }
        public string? LicencePlate { get; set; }
        public Guid? VehicleId { get; set; }
        public bool PagingEnable { get; set; } = true;
        public int? NoStatusRequestId { get; set; }
        public int[]? NoTypeRequestId { get; set; } = Array.Empty<int>();

    }
}
