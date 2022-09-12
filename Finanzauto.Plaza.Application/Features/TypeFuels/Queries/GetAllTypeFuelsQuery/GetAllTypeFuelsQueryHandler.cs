
using AutoMapper;
using Finanzauto.Plaza.Application.Contracts.Persistence;
using Finanzauto.Plaza.Application.Exceptions;
using Finanzauto.Plaza.Application.Features.Shared.VMs;
using Finanzauto.Plaza.Application.Features.StatusVehicles.GetAllStatusVehiclesQuery;
using Finanzauto.Plaza.Domain;
using MediatR;

namespace Finanzauto.Plaza.Application.Features.TypeFuels.Queries.GetAllTypeFuelsQuery
{
    public class GetAllTypeFuelsQueryHandler : IRequestHandler<GetAllTypeFuelsQuery, List<TypeFuelVM>>
    {
        private readonly IUnitOfWork _unitOfWork;
        private readonly IMapper _mapper;

        public GetAllTypeFuelsQueryHandler(IUnitOfWork unitOfWork, IMapper mapper)
        {
            _unitOfWork = unitOfWork;
            _mapper = mapper;
        }

        public async Task<List<TypeFuelVM>> Handle(GetAllTypeFuelsQuery request, CancellationToken cancellationToken)
        {
            var typeFuels = await _unitOfWork.Repository<TypeFuel>().GetAllAsync();
            if (!typeFuels.Any()) throw new NotFoundException("No hay tipos de combustibles registrados");
            var typeFuelVMs = _mapper.Map<List<TypeFuelVM>>(typeFuels);

            return typeFuelVMs;
        }
    }
}
