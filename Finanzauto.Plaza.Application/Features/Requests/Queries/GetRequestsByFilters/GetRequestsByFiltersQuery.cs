using Finanzauto.Plaza.Application.Features.Shared.Queries;
using Finanzauto.Plaza.Application.Features.Shared.VMs;
using MediatR;

namespace Finanzauto.Plaza.Application.Features.Requests.Queries.GetRequestsByFilters
{
    public class GetRequestsByFiltersQuery : PaginationBaseQuery, IRequest<PaginationVM<RequestVM>>
    {
        public Guid? ProviderId { get; set; }
        public int? StatusId { get; set; }
        public int TypeRequestId { get; set; }
        public string? LicencePlate { get; set; }
    }
}

