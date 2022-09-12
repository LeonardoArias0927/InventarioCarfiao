using AutoMapper;
using Finanzauto.Plaza.Application.Contracts.Persistence;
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

        public CreateVehicleCommandHandler(IUnitOfWork unitOfWork, IMapper mapper, ILogger<CreateVehicleCommandHandler> logger)
        {
            _unitOfWork = unitOfWork;
            _mapper = mapper;
            _logger = logger;
        }

        public async Task<Guid> Handle(CreateVehicleCommand request, CancellationToken cancellationToken)
        {
            var vehicleEntity = _mapper.Map<Vehicle>(request);
            var newVehicle = await _unitOfWork.Repository<Vehicle>().AddAsync(vehicleEntity);

            _logger.LogInformation($"El vehiculo con placa {newVehicle.LicencePlate} ha sido creado exitosamente.");

            return newVehicle.VehicleId;
        }
    }
}
