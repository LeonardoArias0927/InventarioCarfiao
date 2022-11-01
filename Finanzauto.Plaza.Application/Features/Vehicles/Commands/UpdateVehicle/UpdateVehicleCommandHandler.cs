using AutoMapper;
using Finanzauto.Plaza.Application.Contracts.Persistence;
using Finanzauto.Plaza.Application.Exceptions;
using Finanzauto.Plaza.Application.Features.Configurations.Queries.GetConfigurationByKey;
using Finanzauto.Plaza.Application.Features.Shared.VMs;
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

            List<Feature> features = (List<Feature>)await _unitOfWork.Repository<Feature>().GetAllAsync();
            decimal interest = request.Interest > 0 ? (decimal)request.Interest : Decimal.Parse(_mediator.Send(new GetConfigurationByKeyQuery("PorcentajeInteresVehiculo")).Result.Value);
            decimal grossValue = (decimal) (request.GrossValue.HasValue || request.GrossValue > 0 ? request.GrossValue : vehicleToUpdate.GrossValue);
            decimal term = request.Term.HasValue && request.Term > 0 ? (decimal)request.Term : _unitOfWork.Repository<Term>().GetAllAsync().Result.FirstOrDefault(x => x.Default == true).NumMonths;

            // LR | 24/10/2022 | Valida que el carro no esté vendido para poder actualizar los valores adicionales, la cuota inicial y el plazo
            if (vehicleToUpdate.StatusVehicleId != 4)
            {
                PriceCalculatorVM priceCalculator = new VehicleVM().GetTotalValueVehicle(features,0, grossValue, (decimal)vehicleToUpdate.InitialFee, term, interest);

                vehicleToUpdate.RealValue = priceCalculator.RealValue;
                vehicleToUpdate.MonthlyFee = priceCalculator.MonthlyFee;
                vehicleToUpdate.Term = priceCalculator.Term;
                vehicleToUpdate.LicencePlatePair = Int32.Parse(vehicleToUpdate.LicencePlate.Substring(vehicleToUpdate.LicencePlate.Length - 1, 1)) % 2 == 0 ? true : false;
            }

            _mapper.Map(request, vehicleToUpdate, typeof(UpdateVehicleCommand), typeof(Vehicle));

            await _unitOfWork.Repository<Vehicle>().UpdateAsync(vehicleToUpdate);

            _logger.LogInformation($"Se actualizó el vehiculo con id {request.VehicleId}");

            return vehicleToUpdate.VehicleId;
            
        }
    }
}
