using AutoMapper;
using Finanzauto.Plaza.Application.Contracts.Persistence;
using Finanzauto.Plaza.Application.Exceptions;
using Finanzauto.Plaza.Application.Features.Configurations.Queries.GetConfigurationByKey;
using Finanzauto.Plaza.Application.Features.Shared.VMs;
using Finanzauto.Plaza.Application.Specifications.Vehicles;
using Finanzauto.Plaza.Domain;
using MediatR;
using Microsoft.Extensions.Logging;
using System.Collections.Generic;
using System.Security.Cryptography.X509Certificates;

namespace Finanzauto.Plaza.Application.Features.Vehicles.Commands.CreateVehicle
{
    public class CreateVehicleCommandHandler : IRequestHandler<CreateVehicleCommand, Guid>
    {
        private readonly IUnitOfWork _unitOfWork;
        private readonly IMapper _mapper;
        private readonly ILogger<CreateVehicleCommandHandler> _logger;
        private readonly IMediator _mediator;
        public CreateVehicleCommandHandler(IUnitOfWork unitOfWork, IMapper mapper, ILogger<CreateVehicleCommandHandler> logger, IMediator mediator)
        {
            _unitOfWork = unitOfWork;
            _mapper = mapper;
            _logger = logger;
            _mediator = mediator;
        }

        public async Task<Guid> Handle(CreateVehicleCommand request, CancellationToken cancellationToken)
        {
            var spec = new VehiclesWithRelatedDataSpecification(new VehiclesWithRelatedDataSpecificationParams() { LicencePlate = request.LicencePlate });
            var vehicleExist = await _unitOfWork.Repository<Vehicle>().GetAllWithSpec(spec);

            if (vehicleExist.Any() && !string.IsNullOrEmpty(vehicleExist.FirstOrDefault(x => x.StatusVehicleId != 4).ModelId))
                throw new BadRequestException("Error: ya exite un vehiculo (no vendido) con esa placa");

            decimal percentage = Decimal.Parse(_mediator.Send(new GetConfigurationByKeyQuery("PorcentajeCuotaInicial")).Result.Value);
            decimal interestDefault = Decimal.Parse(_mediator.Send(new GetConfigurationByKeyQuery("PorcentajeInteresVehiculo")).Result.Value);
            decimal termDefault = _unitOfWork.Repository<Term>().GetAllAsync().Result.FirstOrDefault(x=> x.Default ==  true).NumMonths;

            List<Feature> features = (List<Feature>)await _unitOfWork.Repository<Feature>().GetAllAsync();

            var vehicleEntity = _mapper.Map<Vehicle>(request);
            // LR | 21/10/2022 | Calculo cuota inicial
            vehicleEntity.InitialFee = (request.GrossValue * percentage);

            // LR | 24/10/2022 | Calculo valor total del vehiculo
            PriceCalculatorVM priceCalculator = new VehicleVM().GetTotalValueVehicle(features, 0, (decimal)vehicleEntity.GrossValue, (decimal)vehicleEntity.InitialFee, termDefault, interestDefault);

            vehicleEntity.RealValue = priceCalculator.RealValue;
            vehicleEntity.MonthlyFee = priceCalculator.MonthlyFee;
            vehicleEntity.Term = priceCalculator.Term;
            vehicleEntity.LicencePlatePair = Int32.Parse(vehicleEntity.LicencePlate.Substring(vehicleEntity.LicencePlate.Length - 1, 1)) % 2 == 0 ? true : false;

            // LR | 21/10/2022 | Guarda
            var newVehicle = await _unitOfWork.Repository<Vehicle>().AddAsync(vehicleEntity);

            _logger.LogInformation($"El vehiculo con placa {newVehicle.LicencePlate} ha sido creado exitosamente.");

            return newVehicle.VehicleId;
        }
    }
}
