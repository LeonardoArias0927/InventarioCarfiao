using AutoMapper;
using Finanzauto.Plaza.Application.Contracts.Persistence;
using Finanzauto.Plaza.Application.Exceptions;
using Finanzauto.Plaza.Domain;
using MediatR;
using Microsoft.Extensions.Logging;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Finanzauto.Plaza.Application.Features.Vehicles.Commands.UpdateVehicle
{
    public class UpdateVehicleCommandHandler : IRequestHandler<UpdateVehicleCommand, Guid>
    {
        private readonly IUnitOfWork _unitOfWork;
        private readonly IMapper _mapper;
        private readonly ILogger<UpdateVehicleCommandHandler> _logger;

        public UpdateVehicleCommandHandler(IUnitOfWork unitOfWork, IMapper mapper, ILogger<UpdateVehicleCommandHandler> logger)
        {
            _unitOfWork = unitOfWork;
            _mapper = mapper;
            _logger = logger;
        }

        public async Task<Guid> Handle(UpdateVehicleCommand request, CancellationToken cancellationToken)
        {
            var vehicleToUpdate = await _unitOfWork.Repository<Vehicle>().GetByIdAsync(request.VehicleId);

            if (vehicleToUpdate == null)
            {
                _logger.LogError($"No se encontró el vehiculo con id {request.VehicleId}");
                throw new NotFoundException($"No se encontró el vehiculo con id {request.VehicleId}");
            }

            _mapper.Map(request, vehicleToUpdate, typeof(UpdateVehicleCommand), typeof(Vehicle));

            await _unitOfWork.Repository<Vehicle>().UpdateAsync(vehicleToUpdate);

            _logger.LogInformation($"Se actualizó el vehiculo con id {request.VehicleId}");

            return vehicleToUpdate.VehicleId;
            
        }
    }
}
