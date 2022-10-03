using AutoMapper;
using Finanzauto.Plaza.Application.Contracts.Persistence;
using Finanzauto.Plaza.Application.Exceptions;
using Finanzauto.Plaza.Application.Features.Configurations.Queries.GetConfigurationByKey;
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
        private readonly IMediator _mediator;
        private readonly IMapper _mapper;
        private readonly ILogger<UpdateVehicleCommandHandler> _logger;

        public UpdateVehicleCommandHandler(IUnitOfWork unitOfWork, IMapper mapper, ILogger<UpdateVehicleCommandHandler> logger, IMediator mediator)
        {
            _unitOfWork = unitOfWork;
            _mapper = mapper;
            _logger = logger;
            _mediator = mediator;
        }

        public async Task<Guid> Handle(UpdateVehicleCommand request, CancellationToken cancellationToken)
        {
            var vehicleToUpdate = await _unitOfWork.Repository<Vehicle>().GetByIdAsync(request.VehicleId);

            if (vehicleToUpdate == null)
            {
                _logger.LogError($"No se encontró el vehiculo con id {request.VehicleId}");
                throw new NotFoundException($"No se encontró el vehiculo con id {request.VehicleId}");
            }

            decimal porcentaje = Decimal.Parse(_mediator.Send(new GetConfigurationByKeyQuery("PorcentajeCuotaInicial")).Result.Value);
            List<Feature> features = (List<Feature>)await _unitOfWork.Repository<Feature>().GetAllAsync();
            decimal valores = 0;

            foreach (var item in features)
            {
                valores += item.IsPorcentage ? ((decimal)request.GrossValue * item.Value) / 100 : item.Value;
            }

            vehicleToUpdate.InitialFee = (request.GrossValue * porcentaje) / 100;
            vehicleToUpdate.RealValue = (decimal)(vehicleToUpdate.GrossValue - vehicleToUpdate.InitialFee) + valores;

            _mapper.Map(request, vehicleToUpdate, typeof(UpdateVehicleCommand), typeof(Vehicle));

            await _unitOfWork.Repository<Vehicle>().UpdateAsync(vehicleToUpdate);

            _logger.LogInformation($"Se actualizó el vehiculo con id {request.VehicleId}");

            return vehicleToUpdate.VehicleId;
            
        }
    }
}
