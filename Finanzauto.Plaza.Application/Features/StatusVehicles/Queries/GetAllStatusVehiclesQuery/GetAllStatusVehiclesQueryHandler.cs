using AutoMapper;
using Finanzauto.Plaza.Application.Contracts.Persistence;
using Finanzauto.Plaza.Application.Exceptions;
using Finanzauto.Plaza.Application.Features.Shared.VMs;
using Finanzauto.Plaza.Domain;
using MediatR;

namespace Finanzauto.Plaza.Application.Features.StatusVehicles.GetAllStatusVehiclesQuery
{
    public class GetAllStatusVehiclesQueryHandler : IRequestHandler<GetAllStatusVehiclesQuery, List<StatusVehicleVM>>
    {
        private readonly IUnitOfWork _unitOfWork;
        private readonly IMapper _mapper;

        public GetAllStatusVehiclesQueryHandler(IUnitOfWork unitOfWork, IMapper mapper)
        {
            _unitOfWork = unitOfWork;
            _mapper = mapper;
        }

        public async Task<List<StatusVehicleVM>> Handle(GetAllStatusVehiclesQuery request, CancellationToken cancellationToken)
        {
            var statusVehicles = await _unitOfWork.Repository<StatusVehicle>().GetAllAsync();
            if (!statusVehicles.Any()) throw new NotFoundException("No hay estados de vehiculo registrados");
            var stausVehicleVMs = _mapper.Map<List<StatusVehicleVM>>(statusVehicles);

            return stausVehicleVMs;
        }
    }
}
