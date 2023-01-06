using Finanzauto.Plaza.Domain;

namespace Finanzauto.Plaza.Application.Specifications.Requests
{
    public class RequestsWithRelatedDataSpecification : BaseSpecification<Request>
    {
        public RequestsWithRelatedDataSpecification(RequestsWithRelatedDataSpecificationParams specificationParams) : base
        ( so =>
            (String.IsNullOrEmpty(specificationParams.ProviderId) || so.ProviderId == specificationParams.ProviderId) &&
            (!specificationParams.TypeRequestId.HasValue || so.TypeRequestId == specificationParams.TypeRequestId) &&
            (!specificationParams.RequestId.HasValue || so.Id == specificationParams.RequestId) &&
            (String.IsNullOrEmpty(specificationParams.LicencePlate) || so.Vehicle.LicencePlate == specificationParams.LicencePlate) &&
            (!specificationParams.StatusId.HasValue || so.StatusRequestId == specificationParams.StatusId)
        )
        {
            if (specificationParams.PagingEnable)
                ApplyPaging(specificationParams.PageSize * (specificationParams.PageIndex - 1), specificationParams.PageSize);

        }
    }
}
