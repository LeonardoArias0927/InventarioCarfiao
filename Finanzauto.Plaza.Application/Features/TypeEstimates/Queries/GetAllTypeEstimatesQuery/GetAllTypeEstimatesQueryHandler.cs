using AutoMapper;
using Finanzauto.Plaza.Application.Contracts.Persistence;
using Finanzauto.Plaza.Application.Exceptions;
using Finanzauto.Plaza.Application.Features.Shared.VMs;
using Finanzauto.Plaza.Domain;
using MediatR;

namespace Finanzauto.Plaza.Application.Features.TypeEstimates.Queries.GetAllTypeEstimatesQuery
{
    public class GetAllTypeEstimatesQueryHandler : IRequestHandler<GetAllTypeEstimatesQuery, List<TypeEstimateVM>>
    {
        private readonly IUnitOfWork _unitOfWork;
        private readonly IMapper _mapper;

        public GetAllTypeEstimatesQueryHandler(IUnitOfWork unitOfWork, IMapper mapper)
        {
            _unitOfWork = unitOfWork;
            _mapper = mapper;
        }

        public async Task<List<TypeEstimateVM>> Handle(GetAllTypeEstimatesQuery request, CancellationToken cancellationToken)
        {
            var typeEstimates = await _unitOfWork.Repository<TypeEstimate>().GetAllAsync();
            if (!typeEstimates.Any()) throw new NotFoundException("No hay tipos de cotizaciones registradas");
            var typeEstimateVMs = _mapper.Map<List<TypeEstimateVM>>(typeEstimates);

            return typeEstimateVMs.OrderBy(x => x.Name).ToList();

        }
    }
}
