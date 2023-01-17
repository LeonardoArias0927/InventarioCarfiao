using Finanzauto.Plaza.Domain;

namespace Finanzauto.Plaza.Application.Specifications.Requests
{
    public class RequestsWithRelatedDataCountingSpecification : BaseSpecification<Request>
    {
        public RequestsWithRelatedDataCountingSpecification(RequestsWithRelatedDataSpecificationParams specificationParams) : base
        (so =>
            (String.IsNullOrEmpty(specificationParams.ProviderId) || so.ProviderId == specificationParams.ProviderId) &&
            (!specificationParams.TypeRequestId.HasValue || so.TypeRequestId == specificationParams.TypeRequestId) &&
            (!specificationParams.RequestId.HasValue || so.Id == specificationParams.RequestId) &&
            (!specificationParams.VehicleId.HasValue || so.VehicleId == specificationParams.VehicleId) &&
            (String.IsNullOrEmpty(specificationParams.LicencePlate) || so.Vehicle.LicencePlate == specificationParams.LicencePlate) &&
            (!specificationParams.StatusId.HasValue || so.StatusRequestId == specificationParams.StatusId)
        )
        { }
    }
}
