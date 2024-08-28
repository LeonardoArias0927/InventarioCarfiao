using AutoMapper;
using Finanzauto.Plaza.Application.Contracts.Persistence;
using Finanzauto.Plaza.Application.Exceptions;
using Finanzauto.Plaza.Application.Features.Shared.VMs;
using Finanzauto.Plaza.Application.Specifications.Images;
using Finanzauto.Plaza.Application.Specifications.Vehicles;
using Finanzauto.Plaza.Domain;
using MediatR;

namespace Finanzauto.Plaza.Application.Features.Vehicles.Queries.GetVehicleById
{
    public class GetVehicleByIdQueryHandler : IRequestHandler<GetVehicleByIdQuery, VehicleVM>
    {
        private readonly IUnitOfWork _unitOfWork;
        private readonly IMapper _mapper;
        private readonly IMediator _mediator;
        public GetVehicleByIdQueryHandler(IUnitOfWork unitOfWork, IMapper mapper, IMediator mediator)
        {
            _unitOfWork = unitOfWork;
            _mapper = mapper;
            _mediator = mediator;
        }

        public async Task<VehicleVM> Handle(GetVehicleByIdQuery request, CancellationToken cancellationToken)
        {
            var spec = new VehicleByIdSpecification(request.Id);
            var vehicle = await _unitOfWork.Repository<Vehicle>().GetByIdWithSpec(spec);

            if (vehicle == null)
            {
                throw new NotFoundException("Vehicle not found");
            }

            var vehicleVM = _mapper.Map<VehicleVM>(vehicle);
            
            var specImage = new ImagesByVehicleIdSpecification(vehicle.VehicleId);
            var imagesVehicle = await _unitOfWork.Repository<Image>().GetAllWithSpec(specImage);
            if (imagesVehicle.Count() > 0)
                vehicleVM.RouteImageMain = imagesVehicle[0].Route;

            var rate = new PriceCalculatorVM(_unitOfWork, _mediator).getRate().Item1;

            vehicleVM.Service = _unitOfWork.Repository<Service>().GetByIdAsync(vehicle.ServiceId).Result.Name;
            vehicleVM.Origin = _unitOfWork.Repository<Origin>().GetByIdAsync(vehicle.OriginId).Result.Name;
            vehicleVM.Condition = _unitOfWork.Repository<Condition>().GetByIdAsync(vehicle.ConditionId).Result.Name;
            vehicleVM.StatusVehicle = _unitOfWork.Repository<StatusVehicle>().GetByIdAsync(vehicle.StatusVehicleId).Result.Name;
            vehicleVM.TypeFuel =  _unitOfWork.Repository<TypeFuel>().GetByIdAsync(vehicle.TypeFuelId).Result.Name;
            vehicleVM.Office = _unitOfWork.Repository<Office>().GetByIdAsync((int)vehicle.OfficeId).Result.Name;
            vehicleVM.TypeBodywork = _unitOfWork.Repository<TypeBodywork>().GetByIdAsync(vehicle.TypeBodyworkId).Result.Name;
            vehicleVM.TypeTransmission = _unitOfWork.Repository<TypeTransmission>().GetByIdAsync(vehicle.TypeTransmissionId).Result.Name;
            vehicleVM.GPSValue = _unitOfWork.Repository<Feature>().GetAllAsync().Result.FirstOrDefault(x => x.Name.Contains("GPS")).Value;
            vehicleVM.CityName = _unitOfWork.Repository<City>().GetAllAsync().Result.FirstOrDefault(x => x.Code == vehicleVM.CityCode).Name;
            vehicleVM.TypeTraction = _unitOfWork.Repository<TypeTraction>().GetByIdAsync(vehicleVM.TypeTractionId).Result.Name;
            vehicleVM.Rate = rate;
            return vehicleVM;
        }
    }
}
