using AutoMapper;
using Finanzauto.Plaza.Application.Contracts.Persistence;
using Finanzauto.Plaza.Application.Exceptions;
using Finanzauto.Plaza.Application.Features.Shared.VMs;
using Finanzauto.Plaza.Application.Features.TypeRequests.Queries.GetAllTypeRequestsQuery;
using Finanzauto.Plaza.Domain;
using MediatR;

namespace Finanzauto.Plaza.Application.Features.TypeVisits.Queries.GetAllTypeVisitsQuery
{
    public class GetAllTypeVisitsQueryHandler : IRequestHandler<GetAllTypeVisitsQuery, List<TypeVisitVM>>
    {
        private readonly IUnitOfWork _unitOfWork;
        private readonly IMapper _mapper;

        public GetAllTypeVisitsQueryHandler(IUnitOfWork unitOfWork, IMapper mapper)
        {
            _unitOfWork = unitOfWork;
            _mapper = mapper;
        }

        public async Task<List<TypeVisitVM>> Handle(GetAllTypeVisitsQuery request, CancellationToken cancellationToken)
        {
            var typeVisit = await _unitOfWork.Repository<TypeVisit>().GetAllAsync();
            if (!typeVisit.Any()) throw new NotFoundException("No hay tipos de visita registradas");
            var typeVisitVMs = _mapper.Map<List<TypeVisitVM>>(typeVisit);

            return typeVisitVMs;
        }

    }
}
