using AutoMapper;
using Finanzauto.Plaza.Application.Contracts.Persistence;
using Finanzauto.Plaza.Application.Exceptions;
using Finanzauto.Plaza.Application.Features.Shared.VMs;
using Finanzauto.Plaza.Application.Features.TypeTractions.Queries.GetAllTypeTractionsQuery;
using Finanzauto.Plaza.Domain;
using MediatR;

namespace Finanzauto.Plaza.Application.Features.TypeRequests.Queries.GetAllTypeRequestsQuery
{
    public class GetAllTypeRequestsQueryHandler : IRequestHandler<GetAllTypeRequestsQuery, List<TypeRequestVM>>
    {
        private readonly IUnitOfWork _unitOfWork;
        private readonly IMapper _mapper;

        public GetAllTypeRequestsQueryHandler(IUnitOfWork unitOfWork, IMapper mapper)
        {
            _unitOfWork = unitOfWork;
            _mapper = mapper;
        }

        public async Task<List<TypeRequestVM>> Handle(GetAllTypeRequestsQuery request, CancellationToken cancellationToken)
        {
            var typeRequest = await _unitOfWork.Repository<TypeRequest>().GetAllAsync();
            if (!typeRequest.Any()) throw new NotFoundException("No hay tipos de tracción registradas");
            var typeRequestVMs = _mapper.Map<List<TypeRequestVM>>(typeRequest);

            return typeRequestVMs;
        }

    }
}
