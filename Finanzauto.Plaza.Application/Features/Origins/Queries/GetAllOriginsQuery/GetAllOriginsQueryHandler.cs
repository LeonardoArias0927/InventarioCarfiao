using AutoMapper;
using Finanzauto.Plaza.Application.Contracts.Persistence;
using Finanzauto.Plaza.Application.Exceptions;
using Finanzauto.Plaza.Application.Features.Shared.VMs;
using Finanzauto.Plaza.Application.Features.Origins.Queries.GetAllOriginsQuery;
using Finanzauto.Plaza.Domain;
using MediatR;

namespace Finanzauto.Plaza.Application.Features.Origins.Queries.GetAllOriginsQuery
{
    public class GetAllOriginsQueryHandler : IRequestHandler<GetAllOriginsQuery, List<OriginVM>>
    {
        private readonly IUnitOfWork _unitOfWork;
        private readonly IMapper _mapper;

        public GetAllOriginsQueryHandler(IUnitOfWork unitOfWork, IMapper mapper)
        {
            _unitOfWork = unitOfWork;
            _mapper = mapper;
        }

        public async Task<List<OriginVM>> Handle(GetAllOriginsQuery request, CancellationToken cancellationToken)
        {
            var origins = await _unitOfWork.Repository<Origin>().GetAllAsync();
            if (!origins.Any()) throw new NotFoundException("No hay origenes registrados");
            var originsVM = _mapper.Map<List<OriginVM>>(origins);


            return originsVM;
        }
    }
}
