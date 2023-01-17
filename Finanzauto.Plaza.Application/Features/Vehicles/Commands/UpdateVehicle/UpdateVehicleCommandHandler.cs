using AutoMapper;
using Finanzauto.Plaza.Application.Contracts.Persistence;
using Finanzauto.Plaza.Application.Exceptions;
using Finanzauto.Plaza.Application.Features.Configurations.Queries.GetConfigurationByKey;
using Finanzauto.Plaza.Application.Features.Shared.VMs;
using Finanzauto.Plaza.Domain;
using MediatR;
using Microsoft.Extensions.Logging;
using Newtonsoft.Json.Linq;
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

            // LR | 24/10/2022 | Valida que el carro no esté vendido para poder actualizar los valores adicionales, la cuota inicial y el plazo
            // LR | 16/12/2022 | No se pueden realizar calculos sin el valor del seguro
            if (vehicleToUpdate.StatusVehicleId != 4 && vehicleToUpdate.VHInsurance != 0)
            {
                decimal grossValue = (decimal)(request.GrossValue.HasValue || request.GrossValue > 0 ? request.GrossValue : vehicleToUpdate.GrossValue);
                int? term = request.Term.HasValue && request.Term > 0 ? request.Term : _unitOfWork.Repository<Term>().GetAllAsync().Result.FirstOrDefault(x => x.Default == true).NumMonths;
                request.Interest = request.Interest == null ? 0 : request.Interest;

                PriceCalculatorVM priceCalculator = await new PriceCalculatorVM(_unitOfWork, _mediator).GetTotalValueVehicleAsync(grossValue, (decimal)vehicleToUpdate.InitialFee, term, (decimal)request.Interest, vehicleToUpdate.VHInsurance, vehicleToUpdate.BasicMaintenance);

                vehicleToUpdate.RealValue = priceCalculator.RealValue;
                vehicleToUpdate.AddValues = priceCalculator.AddValues;
                vehicleToUpdate.MonthlyFee = priceCalculator.MonthlyFee;
                vehicleToUpdate.InsuraceFinancialProtection = priceCalculator.InsuraceFinancialProtection;
                vehicleToUpdate.AccidentInsurance = priceCalculator.AccidentInsurance;
                vehicleToUpdate.LifeInsurance = priceCalculator.LifeInsurance;
                vehicleToUpdate.UnlimitedWashes = priceCalculator.UnlimitedWashes;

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
