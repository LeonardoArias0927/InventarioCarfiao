using AutoMapper;
using Finanzauto.Plaza.Application.Contracts.Persistence;
using Finanzauto.Plaza.Application.Features.Shared.Queries;
using Finanzauto.Plaza.Application.Features.Shared.VMs;
using Finanzauto.Plaza.Application.Specifications.Requests;
using Finanzauto.Plaza.Domain;
using MediatR;

namespace Finanzauto.Plaza.Application.Features.Requests.Queries.GetRequestsByFilters
{
    public class GetRequestsByFiltersQueryHandler : IRequestHandler<GetRequestsByFiltersQuery, PaginationVM<RequestVM>>
    {
        private readonly IUnitOfWork _unitOfWork;
        private readonly IMapper _mapper;

        public GetRequestsByFiltersQueryHandler(IUnitOfWork unitOfWork, IMapper mapper)
        {
            _unitOfWork = unitOfWork;
            _mapper = mapper;
        }

        public async Task<PaginationVM<RequestVM>> Handle(GetRequestsByFiltersQuery request, CancellationToken cancellationToken)
        {
            var requetsParameters = _mapper.Map<RequestsWithRelatedDataSpecificationParams>(request);

            var spec = new RequestsWithRelatedDataSpecification(requetsParameters);
            var requests = await _unitOfWork.Repository<Request>().GetAllWithSpec(spec);

            var specCount = new RequestsWithRelatedDataCountingSpecification(requetsParameters);
            var totalRequest = await _unitOfWork.Repository<Request>().CountAsync(specCount);

            var rounded = Math.Ceiling(Convert.ToDecimal(totalRequest) / Convert.ToDecimal(request.PageSize));
            var totalPages = Convert.ToInt32(rounded);

            var orders = _mapper.Map<IReadOnlyList<RequestVM>>(requests);

            foreach (var item in orders)
            {
                var _spec = new DetailRequestsByIdSpecification(item.Id);
                var detailRequests = await _unitOfWork.Repository<DetailRequest>().GetAllWithSpec(_spec);
                var detailRequestsVM = _mapper.Map<List<DetailRequestVM>>(detailRequests);

                item.DetailRequests = detailRequestsVM;
            }

            var pagination = new PaginationVM<RequestVM>
            {
                Data = orders,
                Count = totalRequest,
                PageCount = totalPages,
                PageIndex = request.PageIndex,
                PageSize = request.PageSize,
            };
            return pagination;
        }
    }
}
