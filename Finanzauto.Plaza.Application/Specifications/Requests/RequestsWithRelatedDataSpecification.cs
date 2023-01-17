using Finanzauto.Plaza.Domain;

namespace Finanzauto.Plaza.Application.Specifications.Requests
{
    public class RequestsWithRelatedDataSpecification : BaseSpecification<Request>
    {
        public RequestsWithRelatedDataSpecification(RequestsWithRelatedDataSpecificationParams specificationParams) : base
        (so =>
            (String.IsNullOrEmpty(specificationParams.ProviderId) || so.ProviderId == specificationParams.ProviderId) &&
            (!specificationParams.TypeRequestId.HasValue || so.TypeRequestId == specificationParams.TypeRequestId) &&
            (!specificationParams.RequestId.HasValue || so.Id == specificationParams.RequestId) &&
            (!specificationParams.VehicleId.HasValue || so.VehicleId == specificationParams.VehicleId) &&
            (String.IsNullOrEmpty(specificationParams.LicencePlate) || so.Vehicle.LicencePlate == specificationParams.LicencePlate) &&
            (!specificationParams.StatusId.HasValue || so.StatusRequestId == specificationParams.StatusId)
        )
        {
            if (specificationParams.PagingEnable)
                ApplyPaging(specificationParams.PageSize * (specificationParams.PageIndex - 1), specificationParams.PageSize);

            if (!string.IsNullOrEmpty(specificationParams.Sort))
            {

                switch (specificationParams.Sort)
                {
                    case "StatusRequestDesc":
                        AddOrderByDescending(s => s.StatusRequestId);
                        break;
                    case "CreatedDateDesc":
                        AddOrderByDescending(s => s.CreatedDate);
                        break;
                    default:
                        AddOrderBy(s => s.CreatedDate);
                        break;
                }

            }
        }
    }
}
