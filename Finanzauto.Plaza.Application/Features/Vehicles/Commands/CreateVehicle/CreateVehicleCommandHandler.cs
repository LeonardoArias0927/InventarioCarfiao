using AutoMapper;
using Finanzauto.Plaza.Application.Contracts.Persistence;
using Finanzauto.Plaza.Application.Exceptions;
using Finanzauto.Plaza.Application.Features.Configurations.Queries.GetConfigurationByKey;
using Finanzauto.Plaza.Application.Specifications.Vehicles;
using Finanzauto.Plaza.Domain;
using MediatR;
using Microsoft.Extensions.Logging;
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

            decimal porcentaje = Decimal.Parse(_mediator.Send(new GetConfigurationByKeyQuery("PorcentajeCuotaInicial")).Result.Value);
            List<Feature> features = (List<Feature>)await _unitOfWork.Repository<Feature>().GetAllAsync();
           
            decimal valores = 0;
            foreach (var item in features)
                valores +=  item.IsPorcentage? (request.GrossValue * item.Value) / 100 : item.Value;

            var vehicleEntity = _mapper.Map<Vehicle>(request);
            vehicleEntity.InitialFee = (request.GrossValue * porcentaje) / 100;
            vehicleEntity.RealValue = (decimal)(vehicleEntity.GrossValue - vehicleEntity.InitialFee) + valores;

            var newVehicle = await _unitOfWork.Repository<Vehicle>().AddAsync(vehicleEntity);

            _logger.LogInformation($"El vehiculo con placa {newVehicle.LicencePlate} ha sido creado exitosamente.");

            return newVehicle.VehicleId;
        }
    }
}
