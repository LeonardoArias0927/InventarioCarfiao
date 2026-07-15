using AutoMapper;
using Finanzauto.Plaza.Application.Contracts.Persistence;
using Finanzauto.Plaza.Application.Contracts.Services;
using Finanzauto.Plaza.Application.Exceptions;
using Finanzauto.Plaza.Application.Features.Shared.VMs;
using Finanzauto.Plaza.Application.Specifications.Vehicles;
using Finanzauto.Plaza.Domain;
using MediatR;
using Microsoft.Extensions.Logging;

namespace Finanzauto.Plaza.Application.Features.Vehicles.Commands.CreateVehicle
{
    public class CreateVehicleCommandHandler : IRequestHandler<CreateVehicleCommand, Guid>
    {
        private readonly IUnitOfWork _unitOfWork;
        private readonly IMapper _mapper;
        private readonly ILogger<CreateVehicleCommandHandler> _logger;
        private readonly IMediator _mediator;
        private readonly ICreditSimulatorAdapter _creditSimulatorAdapter;
        public CreateVehicleCommandHandler(IUnitOfWork unitOfWork, IMapper mapper, ILogger<CreateVehicleCommandHandler> logger, IMediator mediator, ICreditSimulatorAdapter creditSimulatorAdapter)
        {
            _unitOfWork = unitOfWork;
            _mapper = mapper;
            _logger = logger;
            _mediator = mediator;
            _creditSimulatorAdapter = creditSimulatorAdapter;
        }

        public async Task<Guid> Handle(CreateVehicleCommand request, CancellationToken cancellationToken)
        {
            // LR | 16/12/2022
            request.StatusVehicleId = 2; //Disponible
            request.GrossValueInitial = request.GrossValue; 
            var spec = new VehiclesWithRelatedDataSpecification(new VehiclesWithRelatedDataSpecificationParams() { LicencePlate = request.LicencePlate });
            var vehicleExist = await _unitOfWork.Repository<Vehicle>().GetAllWithSpec(spec);

            if (vehicleExist.Any() && !string.IsNullOrEmpty(vehicleExist.FirstOrDefault(x => x.StatusVehicleId != 4).ModelId))
                throw new BadRequestException("Error: ya exite un vehiculo (no vendido) con esa placa");

            var vehicleEntity = _mapper.Map<Vehicle>(request);
            vehicleEntity.ActiveGPS = null;

            // LR | 21/10/2022 | Calculo cuota inicial
            vehicleEntity.LicencePlatePair = Int32.Parse(vehicleEntity.LicencePlate.Substring(vehicleEntity.LicencePlate.Length - 1, 1)) % 2 == 0 ? true : false;
            
            //Calculos
            var percent = await _unitOfWork.Repository<PercentInsuranceVehicle>().GetAllAsync();
            if (percent == null)
                vehicleEntity.AddPercentInsuranceVH = 1;
            else
            {
                try { vehicleEntity.AddPercentInsuranceVH = percent.FirstOrDefault(x => x.CodeFasecolda == vehicleEntity.CodeFasecolda).Value; }
                catch { vehicleEntity.AddPercentInsuranceVH = 1;}   
            }

            vehicleEntity.CityCode = String.IsNullOrEmpty(vehicleEntity.CityCode) ? "11001" : vehicleEntity.CityCode;
            var zone = _unitOfWork.Repository<City>().GetAllAsync().Result.FirstOrDefault(x => x.Code == vehicleEntity.CityCode).Zone;
            zone = zone == 0 || zone == null ? 1 : zone;
            decimal rates = 0;
            
            try
            {
                rates = _unitOfWork.Repository<Rate>().GetAllAsync()
               .Result.FirstOrDefault(x => (Int32.Parse(vehicleEntity.Model) >= Int32.Parse(x.ModelMin) && Int32.Parse(vehicleEntity.Model) >= Int32.Parse(x.ModelMin))
                                      && x.ClassId.Split(",").Contains(vehicleEntity.ClassId) && x.Zone == zone).Percent;
            }
            catch
                {
                rates = _unitOfWork.Repository<Rate>().GetAllAsync()
               .Result.FirstOrDefault(x => (Int32.Parse(vehicleEntity.Model) >= Int32.Parse(x.ModelMin) && Int32.Parse(vehicleEntity.Model) >= Int32.Parse(x.ModelMin)) && x.Zone == zone).Percent;
            }

            PriceCalculatorVM priceCalculator = await _creditSimulatorAdapter.CalculateVehiclePrices(vehicleEntity, rates);

            vehicleEntity.RealValue = priceCalculator.RealValue;
            vehicleEntity.AddValues = priceCalculator.AddValues;
            vehicleEntity.MonthlyFee = priceCalculator.MonthlyFee;
            vehicleEntity.AccidentInsurance = priceCalculator.AccidentInsurance;
            vehicleEntity.LifeInsurance = priceCalculator.LifeInsurance;
            vehicleEntity.Term = priceCalculator.Term;
            vehicleEntity.VhInsurance = priceCalculator.VhInsurance;
            vehicleEntity.InitialFee = priceCalculator.InitialFee;

            // LR | 21/10/2022 | Guarda
            var newVehicle = await _unitOfWork.Repository<Vehicle>().AddAsync(vehicleEntity);

            _logger.LogInformation($"El vehiculo con placa {newVehicle.LicencePlate} ha sido creado exitosamente.");

            return newVehicle.VehicleId;
        }
    }
}
