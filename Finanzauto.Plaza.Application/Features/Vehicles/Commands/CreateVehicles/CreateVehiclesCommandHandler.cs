using AutoMapper;
using Finanzauto.Plaza.Application.Contracts.Persistence;
using Finanzauto.Plaza.Application.Contracts.Services;
using Finanzauto.Plaza.Application.Exceptions;
using Finanzauto.Plaza.Application.Features.Configurations.Queries.GetConfigurationByKey;
using Finanzauto.Plaza.Application.Features.Shared.VMs;
using Finanzauto.Plaza.Application.Features.Vehicles.Commands.CreateVehicle;
using Finanzauto.Plaza.Application.Specifications.Vehicles;
using Finanzauto.Plaza.Domain;
using MediatR;
using Microsoft.Extensions.Logging;

namespace Finanzauto.Plaza.Application.Features.Vehicles.Commands.CreateVehicles
{
    public class CreateVehiclesCommandHandler : IRequestHandler<CreateVehiclesCommand, string>
    {
        private readonly IUnitOfWork _unitOfWork;
        private readonly IMapper _mapper;
        private readonly ILogger<CreateVehicleCommandHandler> _logger;
        private readonly IMediator _mediator;
        private readonly ICreditSimulatorAdapter _creditSimulatorAdapter;
        public CreateVehiclesCommandHandler(IUnitOfWork unitOfWork, IMapper mapper, ILogger<CreateVehicleCommandHandler> logger, IMediator mediator, ICreditSimulatorAdapter creditSimulatorAdapter)
        {
            _unitOfWork = unitOfWork;
            _mapper = mapper;
            _logger = logger;
            _mediator = mediator;
            _creditSimulatorAdapter = creditSimulatorAdapter;
        }

        public async Task<string> Handle(CreateVehiclesCommand request, CancellationToken cancellationToken)
        {
            List<Vehicle> vehicles = new List<Vehicle>();
            for (int i = 0; i < request.vehicles.Count; i++)
            {
                VehicleListVM? item = request.vehicles[i];
                item.StatusVehicleId = 2; //Disponible
                var spec = new VehiclesWithRelatedDataSpecification(new VehiclesWithRelatedDataSpecificationParams() { LicencePlate = item.LicencePlate });
                var vehicleExist = await _unitOfWork.Repository<Vehicle>().GetAllWithSpec(spec);

                if (vehicleExist.Any() && !string.IsNullOrEmpty(vehicleExist.FirstOrDefault(x => x.StatusVehicleId != 4).ModelId))
                    throw new BadRequestException($"Error: ya exite un vehiculo (no vendido) con esa placa: {item.LicencePlate}");

                var vehicleEntity = _mapper.Map<Vehicle>(request);

                // LR | 21/10/2022 | Calculo cuota inicial
                vehicleEntity.LicencePlatePair = Int32.Parse(item.LicencePlate.Substring(item.LicencePlate.Length - 1, 1)) % 2 == 0 ? true : false;
                vehicleEntity.AddPercentInsuranceVH = _unitOfWork.Repository<PercentInsuranceVehicle>().GetAllAsync().Result.FirstOrDefault(x => x.CodeFasecolda == vehicleEntity.CodeFasecolda).Value;
                //Calculos
                item.Interest = item.Interest == null ? 0 : item.Interest;
                item.CityCode = String.IsNullOrEmpty(item.CityCode) ? "11001" : item.CityCode;
                var zone = _unitOfWork.Repository<City>().GetAllAsync().Result.FirstOrDefault(x => x.Code == item.CityCode).Zone;
                zone = zone == 0 || zone == null ? 1 : zone;
                var rates = _unitOfWork.Repository<Rate>().GetAllAsync()
                    .Result.FirstOrDefault(x => (Int32.Parse(item.Model) >= Int32.Parse(x.ModelMin) && Int32.Parse(item.Model) >= Int32.Parse(x.ModelMin))
                                           && x.ClassId.Split(",").Contains(item.ClassId) && x.Zone == zone).Percent;

                PriceCalculatorVM priceCalculator = await _creditSimulatorAdapter.CalculateVehiclePrices(vehicleEntity, rates);

                vehicleEntity.RealValue = priceCalculator.RealValue;
                vehicleEntity.MonthlyFee = priceCalculator.MonthlyFee;
                vehicleEntity.InsuraceFinancialProtection = priceCalculator.InsuraceFinancialProtection;
                vehicleEntity.AccidentInsurance = priceCalculator.AccidentInsurance;
                vehicleEntity.LifeInsurance = priceCalculator.LifeInsurance;
                vehicleEntity.UnlimitedWashes = priceCalculator.UnlimitedWashes;
                vehicleEntity.Term = priceCalculator.Term;
                vehicleEntity.VhInsurance = priceCalculator.VhInsurance;
                vehicleEntity.TotalInsurances = priceCalculator.TotalInsurances;
                vehicleEntity.InitialFee = priceCalculator.InitialFee;
                vehicleEntity.AddValues = priceCalculator.AddValues;

                //
                vehicles.Add(vehicleEntity);
            }
            
            _logger.LogInformation($"los vehiculos han sido creado exitosamente.");

            return "Vehiculos creados exitosamente";
        }
    }
}
