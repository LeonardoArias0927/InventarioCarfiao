using Finanzauto.Plaza.Application.Contracts.Persistence;
using Finanzauto.Plaza.Application.Exceptions;
using Finanzauto.Plaza.Application.Specifications.Vehicles;
using Finanzauto.Plaza.Domain;

using MediatR;

using Microsoft.Extensions.Logging;

namespace Finanzauto.Plaza.Application.Features.Vehicles.Commands.CreateVehicleExternal
{
    public class CreateVehicleExternalCommandHandler : IRequestHandler<CreateVehicleExternalCommand>
    {
        private readonly IUnitOfWork _unitOfWork;
        private readonly ILogger<CreateVehicleExternalCommandHandler> _logger;

        public CreateVehicleExternalCommandHandler(
            IUnitOfWork unitOfWork,
            ILogger<CreateVehicleExternalCommandHandler> logger
        )
        {
            _unitOfWork = unitOfWork;
            _logger = logger;
        }

        public async Task<Unit> Handle(CreateVehicleExternalCommand request, CancellationToken cancellationToken)
        {
            var validator = new CreateVehicleExternalCommandValidator();

            var result = validator.Validate(request);

            if (!result.IsValid)
                throw new BadRequestException($"Existen errores de validación: {string.Join(", ", result.Errors?.Select(_ => _.ErrorMessage))}");

            var spec = new VehiclesWithRelatedDataSpecification(new VehiclesWithRelatedDataSpecificationParams() { LicencePlate = request.LicensePlate });
            var vehicleExist = await _unitOfWork.Repository<Vehicle>().GetAllWithSpec(spec);

            if (vehicleExist.Any() && !string.IsNullOrEmpty(vehicleExist.FirstOrDefault(x => x.StatusVehicleId != 4).ModelId))
                throw new BadRequestException("Ya existe un vehículo (no vendido) registrado con esa placa");

            var vehicleEntity = new Vehicle()
            {
                LicencePlate = request.LicensePlate
            };

            #region Map values

            vehicleEntity.CreatedFromExternalSource = true;
            vehicleEntity.Brand = request.Brand ?? string.Empty;
            vehicleEntity.BrandId = string.Empty;
            vehicleEntity.Line = request.Line ?? string.Empty;
            vehicleEntity.Model = request.Model?.ToString();
            vehicleEntity.ModelId = request.Model?.ToString();
            vehicleEntity.Distplacement = request.EngineCapacity;
            vehicleEntity.Engine = request.EngineNumber;
            vehicleEntity.MainColor = request.Color;
            vehicleEntity.ConditionId = 2; //Usado
            vehicleEntity.DateEntry = DateTime.Now;
            vehicleEntity.StatusVehicleId = 2; //Disponible

            #region Service type

            var serviceType = await _unitOfWork.Repository<Service>().GetAsync(_ => _.Name == request.ServiceType);

            if (serviceType.Any())
                vehicleEntity.ServiceId = serviceType?.FirstOrDefault()?.Id;

            #endregion

            vehicleEntity.Class = request.Class ?? string.Empty;
            vehicleEntity.ClassId = string.Empty;

            #region Carrocería

            var bodyType = await _unitOfWork.Repository<TypeBodywork>().GetAsync(_ => _.Name == request.BodyType);

            if (bodyType.Any())
                vehicleEntity.TypeBodyworkId = bodyType?.FirstOrDefault()?.Id;

            #endregion

            #region Tipo combustible

            var fuelType = await _unitOfWork.Repository<TypeFuel>().GetAsync(_ => _.Name == request.FuelType);

            if (fuelType.Any())
                vehicleEntity.TypeFuelId = fuelType?.FirstOrDefault()?.Id;

            #endregion

            vehicleEntity.Capacity = request.LoadCapacity;
            vehicleEntity.VinNumber = request.VinNumber;
            vehicleEntity.Serie = request.SerialNumber;
            vehicleEntity.ChassisNumber = request.ChassisNumber;
            vehicleEntity.OriginId = request.Origin;
            vehicleEntity.OfficeId = request.Location;
            vehicleEntity.PurchasePrice = request.PurshacePrice;
            vehicleEntity.RealValue = request.Value ?? 0;

            #endregion

            vehicleEntity.LicencePlatePair = Int32.Parse(vehicleEntity.LicencePlate.Substring(vehicleEntity.LicencePlate.Length - 1, 1)) % 2 == 0 ? true : false;

            var newVehicle = await _unitOfWork.Repository<Vehicle>().AddAsync(vehicleEntity);

            _logger.LogInformation($"El vehiculo con placa {newVehicle.LicencePlate} ha sido creado exitosamente desde fuente externa.");

            return Unit.Value;
        }
    }
}
