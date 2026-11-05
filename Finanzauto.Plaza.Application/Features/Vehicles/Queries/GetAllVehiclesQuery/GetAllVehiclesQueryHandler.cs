using AutoMapper;
using Finanzauto.Plaza.Application.Contracts.Persistence;
using Finanzauto.Plaza.Application.Exceptions;
using Finanzauto.Plaza.Application.Features.Shared.VMs;
using Finanzauto.Plaza.Application.Specifications.Images;
using Finanzauto.Plaza.Domain;
using MediatR;


namespace Finanzauto.Plaza.Application.Features.Vehicles.Queries.GetAllVehiclesQuery
{
    public class GetAllVehiclesQueryHandler : IRequestHandler<GetAllVehiclesQuery, List<VehicleVM>>
    {
        private readonly IUnitOfWork _unitOfWork;
        private readonly IMapper _mapper;

        public GetAllVehiclesQueryHandler(IUnitOfWork unitOfWork, IMapper mapper)
        {
            _unitOfWork = unitOfWork;
            _mapper = mapper;
        }

        public async Task<List<VehicleVM>> Handle(GetAllVehiclesQuery request, CancellationToken cancellationToken)
        {
            var vehicles = await _unitOfWork.Repository<Vehicle>().GetAllAsync();
            if (!vehicles.Any()) throw new NotFoundException("No hay vehículos registrados");
            var vehiclesVM = _mapper.Map<List<VehicleVM>>(vehicles);

            foreach (var item in vehiclesVM)
            {
                var spec = new ImagesByVehicleIdSpecification(item.VehicleId);
                var imagesVehicle = await _unitOfWork.Repository<Image>().GetAllWithSpec(spec);
                if (imagesVehicle.Count() > 0)
                    item.RouteImageMain = imagesVehicle[0].Route;

                item.Service = _unitOfWork.Repository<Service>().GetByIdAsync(item.ServiceId).Result.Name;
                item.Origin = _unitOfWork.Repository<Origin>().GetByIdAsync(item.OriginId).Result.Name;
                item.Condition = _unitOfWork.Repository<Condition>().GetByIdAsync(item.ConditionId).Result.Name;
                item.StatusVehicle = _unitOfWork.Repository<StatusVehicle>().GetByIdAsync(item.StatusVehicleId).Result.Name;
                item.TypeFuel = _unitOfWork.Repository<TypeFuel>().GetByIdAsync((int)item.TypeFuelId).Result.Name;
                item.Office = _unitOfWork.Repository<Office>().GetByIdAsync((int)item.OfficeId).Result.Name;
                item.TypeBodywork = _unitOfWork.Repository<TypeBodywork>().GetByIdAsync((int)item.TypeBodyworkId).Result.Name;
                item.TypeTransmission = _unitOfWork.Repository<TypeTransmission>().GetByIdAsync((int)item.TypeTransmissionId).Result.Name;
            }

            return vehiclesVM;
        }
    }
}
