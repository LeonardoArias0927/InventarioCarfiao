using AutoMapper;
using Finanzauto.Plaza.Application.Contracts.Persistence;
using Finanzauto.Plaza.Application.Contracts.Services;
using Finanzauto.Plaza.Application.Exceptions;
using Finanzauto.Plaza.Domain;
using MediatR;
using Microsoft.Extensions.Logging;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Finanzauto.Plaza.Application.Features.Vehicles.Commands.UpdateVehicleStatus
{
    internal class UpdateVehicleStatusCommandHandler :IRequestHandler<UpdateVehicleStatusCommand, Guid>
    {
        private readonly IUnitOfWork _unitOfWork;
        private readonly IMapper _mapper;
        private readonly ILogger<UpdateVehicleStatusCommandHandler> _logger;
        private readonly IDashboardNotifier _dashboardNotifier;
        private readonly ICurrentUserService _currentUserService;

        public UpdateVehicleStatusCommandHandler(IUnitOfWork unitOfWork, IMapper mapper, ILogger<UpdateVehicleStatusCommandHandler> logger, IDashboardNotifier dashboardNotifier, ICurrentUserService currentUserService)
        {
            _unitOfWork = unitOfWork;
            _mapper = mapper;
            _logger = logger;
            _dashboardNotifier = dashboardNotifier;
            _currentUserService = currentUserService;
        }

        public async Task<Guid> Handle(UpdateVehicleStatusCommand request, CancellationToken cancellationToken)
        {
            var vehicleToUpdate = await _unitOfWork.Repository<Vehicle>().GetByIdAsync(request.VehicleId);

            if (vehicleToUpdate == null)
            {
                _logger.LogError($"No se encontró el Vehiculo con el id {request.VehicleId}");
                throw new NotFoundException($"No se encontró el vehiculo con el id {request.VehicleId}");
            }

            _mapper.Map(request, vehicleToUpdate, typeof(UpdateVehicleStatusCommand), typeof(Vehicle));

            await _unitOfWork.Repository<Vehicle>().UpdateAsync(vehicleToUpdate);

            var status = await _unitOfWork.Repository<StatusVehicle>().GetByIdAsync(request.StatusVehicleId);

            await _unitOfWork.Repository<HistoryLog>().AddAsync(new HistoryLog()
            {
                VehicleId = vehicleToUpdate.VehicleId,
                LicensePlate = vehicleToUpdate.LicencePlate,
                Date = DateTime.Now,
                Description = $"Cambio de estado del vehículo a '{status?.Name ?? request.StatusVehicleId.ToString()}'",
                UserId = _currentUserService.GetCurrentUserId()
            });

            _logger.LogInformation($"Se actualizó el estado del vehiculo con id {request.VehicleId}");

            await _dashboardNotifier.NotifyDashboardUpdated(cancellationToken);

            return vehicleToUpdate.VehicleId;
        }
    }
}
