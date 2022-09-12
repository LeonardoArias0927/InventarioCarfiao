
using AutoMapper;
using Finanzauto.Plaza.Application.Contracts.Persistence;
using Finanzauto.Plaza.Application.Exceptions;
using Finanzauto.Plaza.Application.Features.Shared.VMs;
using Finanzauto.Plaza.Application.Features.StatusVehicles.GetAllStatusVehiclesQuery;
using Finanzauto.Plaza.Domain;
using MediatR;

namespace Finanzauto.Plaza.Application.Features.TypeBodyworks.Queries.GetAllTypeBodyworksQuery
{
    public class GetAllTypeBodyworksQueryHandler : IRequestHandler<GetAllTypeBodyworksQuery, List<TypeBodyworkVM>>
    {
        private readonly IUnitOfWork _unitOfWork;
        private readonly IMapper _mapper;

        public GetAllTypeBodyworksQueryHandler(IUnitOfWork unitOfWork, IMapper mapper)
        {
            _unitOfWork = unitOfWork;
            _mapper = mapper;
        }

        public async Task<List<TypeBodyworkVM>> Handle(GetAllTypeBodyworksQuery request, CancellationToken cancellationToken)
        {
            var typeBodyworks = await _unitOfWork.Repository<TypeBodywork>().GetAllAsync();
            if (!typeBodyworks.Any()) throw new NotFoundException("No hay tipos de carrocerias registradas");
            var typeBodyworkVMs = _mapper.Map<List<TypeBodyworkVM>>(typeBodyworks);

            return typeBodyworkVMs;
        }
    }
}
