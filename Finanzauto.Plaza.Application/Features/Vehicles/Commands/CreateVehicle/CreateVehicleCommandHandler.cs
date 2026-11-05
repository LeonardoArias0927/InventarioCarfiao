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
            if (request.StatusVehicleId <= 0)
                request.StatusVehicleId = 2; //Disponible

            request.GrossValueInitial = request.GrossValue;
            var spec = new VehiclesWithRelatedDataSpecification(new VehiclesWithRelatedDataSpecificationParams() { LicencePlate = request.LicencePlate });
            var vehicleExist = await _unitOfWork.Repository<Vehicle>().GetAllWithSpec(spec);

            if (vehicleExist.Any(x => x.StatusVehicleId != 4))
                throw new BadRequestException($"Ya existe un vehículo no vendido registrado con la placa {request.LicencePlate}.");

            Vehicle vehicleEntity;
            try
            {
                vehicleEntity = _mapper.Map<Vehicle>(request);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Los datos del vehículo no tienen el formato esperado.");
                throw new BadRequestException("Los datos del vehículo no tienen el formato esperado.");
            }
            vehicleEntity.ActiveGPS = null;

            // LR | 21/10/2022 | Calculo cuota inicial
            if (string.IsNullOrWhiteSpace(vehicleEntity.LicencePlate)
                || !int.TryParse(vehicleEntity.LicencePlate.Substring(vehicleEntity.LicencePlate.Length - 1, 1), out var lastDigit))
                throw new BadRequestException("La placa del vehículo debe terminar en un dígito para calcular pico y placa.");
            vehicleEntity.LicencePlatePair = lastDigit % 2 == 0;

            //Calculos
            var percent = await _unitOfWork.Repository<PercentInsuranceVehicle>().GetAllAsync();
            if (percent == null)
                vehicleEntity.AddPercentInsuranceVH = 1;
            else
            {
                try { vehicleEntity.AddPercentInsuranceVH = percent.FirstOrDefault(x => x.CodeFasecolda == vehicleEntity.CodeFasecolda).Value; }
                catch { vehicleEntity.AddPercentInsuranceVH = 1; }
            }

            vehicleEntity.CityCode = String.IsNullOrEmpty(vehicleEntity.CityCode) ? "11001" : vehicleEntity.CityCode;

            if (!int.TryParse(vehicleEntity.Model, out _))
                throw new BadRequestException($"El modelo '{vehicleEntity.Model}' no es un año válido.");

            var zone = _unitOfWork.Repository<City>().GetAllAsync().Result.FirstOrDefault(x => x.Code == vehicleEntity.CityCode)?.Zone;
            zone = zone == 0 || zone == null ? 1 : zone;
            decimal rates = 0;

            try
            {
                rates = _unitOfWork.Repository<Rate>().GetAllAsync()
               .Result.FirstOrDefault(x => (Int32.Parse(vehicleEntity.Model) >= Int32.Parse(x.ModelMin) && Int32.Parse(vehicleEntity.Model) >= Int32.Parse(x.ModelMin))
                                      && x.ClassId.Split(",").Contains(vehicleEntity.ClassId) && x.Zone == zone)?.Percent ?? 0;
            }
            catch
            {
                rates = _unitOfWork.Repository<Rate>().GetAllAsync()
               .Result.FirstOrDefault(x => (Int32.Parse(vehicleEntity.Model) >= Int32.Parse(x.ModelMin) && Int32.Parse(vehicleEntity.Model) >= Int32.Parse(x.ModelMin)) && x.Zone == zone)?.Percent ?? 0;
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
