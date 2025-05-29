using AutoMapper;
using Finanzauto.Plaza.Application.Contracts.Persistence;
using Finanzauto.Plaza.Application.Contracts.Services;
using Finanzauto.Plaza.Application.Exceptions;
using Finanzauto.Plaza.Application.Features.Configurations.Queries.GetConfigurationByKey;
using Finanzauto.Plaza.Application.Features.Shared.VMs;
using Finanzauto.Plaza.Domain;
using MediatR;
using Microsoft.Extensions.Logging;

namespace Finanzauto.Plaza.Application.Features.Vehicles.Commands.UpdateVehicle
{
    public class UpdateVehicleCommandHandler : IRequestHandler<UpdateVehicleCommand, Guid>
    {
        private readonly IUnitOfWork _unitOfWork;
        private readonly IMediator _mediator;
        private readonly IMapper _mapper;
        private readonly ILogger<UpdateVehicleCommandHandler> _logger;
        private readonly ICreditSimulatorAdapter _creditSimulatorAdapter;

        public UpdateVehicleCommandHandler(IUnitOfWork unitOfWork, IMapper mapper, ILogger<UpdateVehicleCommandHandler> logger, IMediator mediator, ICreditSimulatorAdapter creditSimulatorAdapter)
        {
            _unitOfWork = unitOfWork;
            _mapper = mapper;
            _logger = logger;
            _mediator = mediator;
            _creditSimulatorAdapter = creditSimulatorAdapter;
        }

        public async Task<Guid> Handle(UpdateVehicleCommand request, CancellationToken cancellationToken)
        {
            var vehicleToUpdate = await _unitOfWork.Repository<Vehicle>().GetByIdAsync(request.VehicleId);

            if (vehicleToUpdate == null)
            {
                _logger.LogError($"No se encontró el vehiculo con id {request.VehicleId}");
                throw new NotFoundException($"No se encontró el vehiculo con id {request.VehicleId}");
            }

            vehicleToUpdate.GrossValueInitial = vehicleToUpdate.GrossValueInitial ?? vehicleToUpdate.GrossValue;

            //LR | 22/02/2023 | Se valida que el valor bruto del vehiculo no sea menor al inicial
            //if (request.GrossValue != null && vehicleToUpdate.GrossValueInitial > request.GrossValue)
            //    throw new Exception("El Valor Bruto del vehiculo no puede ser menor al inicial");

            // LR | 24/10/2022 | Valida que el carro no esté vendido para poder actualizar los valores adicionales, la cuota inicial y el plazo
            if (vehicleToUpdate.StatusVehicleId != 4)
            {
                bool groosValueChanged = request.GrossValue.HasValue || request.GrossValue > 0 ? vehicleToUpdate.GrossValue != request.GrossValue : false;
                decimal grossValue = (decimal)(request.GrossValue.HasValue || request.GrossValue > 0 ? request.GrossValue : vehicleToUpdate.GrossValue);
                vehicleToUpdate.GrossValue = grossValue;

                bool termChanged = request.Term.HasValue && request.Term > 0;
                int? term = request.Term.HasValue && request.Term > 0 ? request.Term : _unitOfWork.Repository<Term>().GetAllAsync().Result.FirstOrDefault(x => x.Default == true).NumMonths;
                request.Interest = request.Interest == null ? 0 : request.Interest;

                bool rateChanged = (!string.IsNullOrEmpty(request.Model) && request.Model != vehicleToUpdate.Model) ||
                (!string.IsNullOrEmpty(request.ClassId) && request.ClassId != vehicleToUpdate.ClassId);

                bool cityChanged = !string.IsNullOrEmpty(request.CityCode) && request.CityCode != vehicleToUpdate.CityCode;
                if (cityChanged)
                    vehicleToUpdate.CityCode = request.CityCode;
                var zone = _unitOfWork.Repository<City>().GetAllAsync().Result.FirstOrDefault(x => x.Code == vehicleToUpdate.CityCode).Zone;
                zone = zone == 0 || zone == null ? 1 : zone;

                decimal rates = 0;
                if (rateChanged)
                {
                    vehicleToUpdate.Model = string.IsNullOrEmpty(request.Model) ? vehicleToUpdate.Model : request.Model;
                    vehicleToUpdate.ClassId = string.IsNullOrEmpty(request.ClassId) ? vehicleToUpdate.ClassId : request.ClassId;
                }
                try
                {
                    rates = _unitOfWork.Repository<Rate>().GetAllAsync()
                    .Result.FirstOrDefault(x => Int32.Parse(vehicleToUpdate.Model) >= Int32.Parse(x.ModelMin) && Int32.Parse(vehicleToUpdate.Model) >= Int32.Parse(x.ModelMin)
                                           && x.ClassId.Split(",").Contains(vehicleToUpdate.ClassId)
                                           && x.Zone == zone).Percent;
                }
                catch
                {
                    rates = _unitOfWork.Repository<Rate>().GetAllAsync()
                   .Result.FirstOrDefault(x => (Int32.Parse(vehicleToUpdate.Model) >= Int32.Parse(x.ModelMin) && Int32.Parse(vehicleToUpdate.Model) >= Int32.Parse(x.ModelMin)) && x.Zone == zone).Percent;
                }

                bool fasecoldaCodeChanged = (request.CodeFasecolda.HasValue && request.CodeFasecolda > 0) && request.CodeFasecolda.ToString().Trim() != vehicleToUpdate.CodeFasecolda;
                if (fasecoldaCodeChanged)
                {
                    vehicleToUpdate.CodeFasecolda = $"0{request.CodeFasecolda.ToString().Trim()}";
                    var percent = await _unitOfWork.Repository<PercentInsuranceVehicle>().GetAllAsync();
                    if (percent == null)
                        vehicleToUpdate.AddPercentInsuranceVH = 1;
                    else
                    {
                        try { vehicleToUpdate.AddPercentInsuranceVH = percent.FirstOrDefault(x => x.CodeFasecolda == vehicleToUpdate.CodeFasecolda).Value; }
                        catch { vehicleToUpdate.AddPercentInsuranceVH = 1; }
                    }
                }

                if (groosValueChanged || termChanged || rateChanged || cityChanged || fasecoldaCodeChanged)
                {
                    PriceCalculatorVM priceCalculator = await _creditSimulatorAdapter.CalculateVehiclePrices(vehicleToUpdate, rates, term: term);

                    vehicleToUpdate.RealValue = priceCalculator.RealValue;
                    vehicleToUpdate.MonthlyFee = priceCalculator.MonthlyFee;
                    vehicleToUpdate.InsuraceFinancialProtection = priceCalculator.InsuraceFinancialProtection;
                    vehicleToUpdate.AccidentInsurance = priceCalculator.AccidentInsurance;
                    vehicleToUpdate.LifeInsurance = priceCalculator.LifeInsurance;
                    vehicleToUpdate.UnlimitedWashes = priceCalculator.UnlimitedWashes;
                    vehicleToUpdate.VhInsurance = priceCalculator.VhInsurance;
                    vehicleToUpdate.Term = priceCalculator.Term;
                    vehicleToUpdate.TotalInsurances = priceCalculator.TotalInsurances;
                    vehicleToUpdate.AddValues = priceCalculator.AddValues;
                    vehicleToUpdate.InitialFee = priceCalculator.InitialFee;
                }

                vehicleToUpdate.LicencePlatePair = Int32.Parse(vehicleToUpdate.LicencePlate.Substring(vehicleToUpdate.LicencePlate.Length - 1, 1)) % 2 == 0 ? true : false;
            }

            _mapper.Map(request, vehicleToUpdate, typeof(UpdateVehicleCommand), typeof(Vehicle));

            await _unitOfWork.Repository<Vehicle>().UpdateAsync(vehicleToUpdate);

            _logger.LogInformation($"Se actualizó el vehiculo con id {request.VehicleId}");

            return vehicleToUpdate.VehicleId;

        }
    }
}
