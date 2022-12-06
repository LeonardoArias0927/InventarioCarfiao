using Finanzauto.Plaza.Domain;

namespace Finanzauto.Plaza.Application.Specifications.Requests
{
    public class RequestsWithRelatedDataSpecification : BaseSpecification<Request>
    {
        public RequestsWithRelatedDataSpecification(RequestsWithRelatedDataSpecificationParams specificationParams) : base
        ( so =>
            (!specificationParams.ProviderId.HasValue || so.ProviderId == specificationParams.ProviderId) &&
            so.TypeRequestId == specificationParams.TypeRequestId &&
            (String.IsNullOrEmpty(specificationParams.LicencePlate) || so.Vehicle.LicencePlate == specificationParams.LicencePlate) &&
            (!specificationParams.StatusId.HasValue || so.StatusVehicleId == specificationParams.StatusId)
        )
        {
            if (specificationParams.PagingEnable)
                ApplyPaging(specificationParams.PageSize * (specificationParams.PageIndex - 1), specificationParams.PageSize);

        }
    }
}
