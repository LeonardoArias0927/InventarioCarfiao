using AutoMapper;
using Finanzauto.Plaza.Application.Contracts.Persistence;
using Finanzauto.Plaza.Application.Features.Shared.Queries;
using Finanzauto.Plaza.Application.Features.Shared.VMs;
using Finanzauto.Plaza.Application.Specifications;
using Finanzauto.Plaza.Application.Specifications.Images;
using Finanzauto.Plaza.Application.Specifications.Vehicles;
using Finanzauto.Plaza.Domain;
using MediatR;

namespace Finanzauto.Plaza.Application.Features.Vehicles.Queries.PaginationVehiclesByFilters
{
    public class PaginationVehiclesByFiltersQueryHandler : IRequestHandler<PaginationVehiclesByFiltersQuery, PaginationVM<VehicleVM>>
    {
        private readonly IUnitOfWork _unitOfWork;
        private readonly IMapper _mapper;
        private readonly IMediator _mediator;
        public PaginationVehiclesByFiltersQueryHandler(IUnitOfWork unitOfWork, IMapper mapper, IMediator mediator)
        {
            _unitOfWork = unitOfWork;
            _mapper = mapper;
            _mediator = mediator;
        }

        public async Task<PaginationVM<VehicleVM>> Handle(PaginationVehiclesByFiltersQuery request, CancellationToken cancellationToken)
        {

            var vehicleParameters = _mapper.Map<VehiclesWithRelatedDataSpecificationParams>(request);
            var spec = new VehiclesWithRelatedDataSpecification(vehicleParameters);
            var vehiclesEntity = await _unitOfWork.Repository<Vehicle>().GetAllWithSpec(spec);
            
            var specCount = new VehiclesWithRelatedDataCountingSpecification(vehicleParameters);
            var totalVehicle = await _unitOfWork.Repository<Vehicle>().CountAsync(specCount);

            var rounded = Math.Ceiling(Convert.ToDecimal(totalVehicle) / Convert.ToDecimal(request.PageSize));
            var totalPages = Convert.ToInt32(rounded);

            var orders = _mapper.Map<IReadOnlyList<VehicleVM>>(vehiclesEntity);
            var rate = new PriceCalculatorVM(_unitOfWork, _mediator).getRate().Item1;
            foreach (var item in orders)
            {
                var specItem = new ImagesByVehicleIdSpecification(item.VehicleId);
                var imagesVehicle = await _unitOfWork.Repository<Image>().GetAllWithSpec(specItem);
                if (imagesVehicle.Count() > 0)
                    item.RouteImageMain = imagesVehicle[0].Route;

                item.Service = _unitOfWork.Repository<Service>().GetByIdAsync(item.ServiceId).Result.Name;
                item.Origin = _unitOfWork.Repository<Origin>().GetByIdAsync(item.OriginId).Result.Name;
                item.Condition = _unitOfWork.Repository<Condition>().GetByIdAsync(item.ConditionId).Result.Name;
                item.StatusVehicle = _unitOfWork.Repository<StatusVehicle>().GetByIdAsync(item.StatusVehicleId).Result.Name;
                item.TypeFuel = _unitOfWork.Repository<TypeFuel>().GetByIdAsync((int)item.TypeFuelId).Result.Name;
                item.Office = _unitOfWork.Repository<Office>().GetByIdAsync((int)item.OfficeId).Result.Name;
                item.TypeBodywork = _unitOfWork.Repository<TypeBodywork>().GetByIdAsync(item.TypeBodyworkId).Result.Name;
                item.TypeTransmission = _unitOfWork.Repository<TypeTransmission>().GetByIdAsync(item.TypeTransmissionId).Result.Name;
                item.TypeTraction = _unitOfWork.Repository<TypeTraction>().GetByIdAsync(item.TypeTractionId).Result.Name;
                item.GPSValue = _unitOfWork.Repository<Feature>().GetAllAsync().Result.FirstOrDefault(x => x.Name.Contains("GPS")).Value;
                item.CityName = _unitOfWork.Repository<City>().GetAllAsync().Result.FirstOrDefault(x => x.Code == item.CityCode).Name;
                item.Rate = rate;
            }

            var pagination = new PaginationVM<VehicleVM>
            {
                Data = orders,
                Count = totalVehicle,
                PageCount = totalPages,
                PageIndex = request.PageIndex,
                PageSize = request.PageSize,
            };
            return pagination;
        }
    }
}
