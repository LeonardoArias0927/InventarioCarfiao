using Finanzauto.Plaza.Domain;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Finanzauto.Plaza.Application.Specifications.Requests
{
    public class RequestsWithRelatedDataCountingSpecification : BaseSpecification<Request>
    {
        public RequestsWithRelatedDataCountingSpecification(RequestsWithRelatedDataSpecificationParams specificationParams) : base
        (so =>
            (!specificationParams.ProviderId.HasValue || so.ProviderId == specificationParams.ProviderId) &&
            so.TypeRequestId == specificationParams.TypeRequestId &&
            (String.IsNullOrEmpty(specificationParams.LicencePlate) || so.Vehicle.LicencePlate == specificationParams.LicencePlate) &&
            (!specificationParams.StatusId.HasValue || so.StatusVehicleId == specificationParams.StatusId)
        )
        { }
    }
}
