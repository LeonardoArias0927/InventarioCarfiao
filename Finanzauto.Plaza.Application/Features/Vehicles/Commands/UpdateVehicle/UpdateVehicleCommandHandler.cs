using AutoMapper;
using Finanzauto.Plaza.Application.Contracts.Persistence;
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

            vehicleToUpdate.GrossValueInitial = vehicleToUpdate.GrossValueInitial ?? vehicleToUpdate.GrossValue;

            //LR | 22/02/2023 | Se valida que el valor bruto del vehiculo no sea menor al inicial
            //if (request.GrossValue != null && vehicleToUpdate.GrossValueInitial > request.GrossValue)
            //    throw new Exception("El Valor Bruto del vehiculo no puede ser menor al inicial");

            // LR | 24/10/2022 | Valida que el carro no esté vendido para poder actualizar los valores adicionales, la cuota inicial y el plazo
            if (vehicleToUpdate.StatusVehicleId != 4)
            {
                decimal percentage = Decimal.Parse(_mediator.Send(new GetConfigurationByKeyQuery("PorcentajeCuotaInicial")).Result.Value);
                percentage = percentage >= 1 ? percentage / 100 : percentage;
                request.GrossValue = request.GrossValue ?? 0;
                vehicleToUpdate.InitialFee = (int?)Math.Round((decimal)(request.GrossValue * percentage));

                decimal grossValue = (decimal)(request.GrossValue.HasValue || request.GrossValue > 0 ? request.GrossValue : vehicleToUpdate.GrossValue);
                int? term = request.Term.HasValue && request.Term > 0 ? request.Term : _unitOfWork.Repository<Term>().GetAllAsync().Result.FirstOrDefault(x => x.Default == true).NumMonths;
                request.Interest = request.Interest == null ? 0 : request.Interest;

                var iva = Decimal.Parse(_mediator.Send(new GetConfigurationByKeyQuery("IvaRequest")).Result.Value);
                iva = iva > 1 ? iva / 100 : iva;
                var salaryMin = _mediator.Send(new GetConfigurationByKeyQuery("PorcentajeDelSalarioMinimo")).Result.Value;
                var primaMin = (Decimal.Parse(salaryMin.Split(",")[0]) * Decimal.Parse(salaryMin.Split(",")[1])) / 100;
                var zone = _unitOfWork.Repository<City>().GetAllAsync().Result.FirstOrDefault(x => x.Code == vehicleToUpdate.CityCode).Zone;
                zone = zone == 0 || zone == null ? 1 : zone;
                decimal rates = 0;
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

                var percent = await _unitOfWork.Repository<PercentInsuranceVehicle>().GetAllAsync();
                if (percent == null)
                    vehicleToUpdate.AddPercentInsuranceVH = 1;
                else
                {
                    try { vehicleToUpdate.AddPercentInsuranceVH = percent.FirstOrDefault(x => x.CodeFasecolda == vehicleToUpdate.CodeFasecolda).Value; }
                    catch { vehicleToUpdate.AddPercentInsuranceVH = 1; }
                }

                PriceCalculatorVM priceCalculator = await new PriceCalculatorVM(_unitOfWork, _mediator).GetTotalValueVehicleAsync(grossValue
                        , (int)vehicleToUpdate.InitialFee, term, (decimal)request.Interest
                        , vehicleToUpdate.BasicMaintenance, primaMin, rates, iva, (decimal)vehicleToUpdate.AddPercentInsuranceVH);

                vehicleToUpdate.RealValue = priceCalculator.RealValue;
                vehicleToUpdate.MonthlyFee = priceCalculator.MonthlyFee;
                vehicleToUpdate.InsuraceFinancialProtection = priceCalculator.InsuraceFinancialProtection;
                vehicleToUpdate.AccidentInsurance = priceCalculator.AccidentInsurance;
                vehicleToUpdate.LifeInsurance = priceCalculator.LifeInsurance;
                vehicleToUpdate.UnlimitedWashes = priceCalculator.UnlimitedWashes;
                vehicleToUpdate.VhInsurance = priceCalculator.VhInsurance;
                vehicleToUpdate.Term = priceCalculator.Term;
                vehicleToUpdate.TotalInsurances = priceCalculator.TotalInsurances;

                var GPSValue = _unitOfWork.Repository<Feature>().GetAllAsync().Result.FirstOrDefault(x => x.Name.Contains("GPS")).Value;
                vehicleToUpdate.AddValues = ((decimal)(priceCalculator.UnlimitedWashes + vehicleToUpdate.BasicMaintenance + GPSValue));
                vehicleToUpdate.LicencePlatePair = Int32.Parse(vehicleToUpdate.LicencePlate.Substring(vehicleToUpdate.LicencePlate.Length - 1, 1)) % 2 == 0 ? true : false;
            }

            _mapper.Map(request, vehicleToUpdate, typeof(UpdateVehicleCommand), typeof(Vehicle));

            await _unitOfWork.Repository<Vehicle>().UpdateAsync(vehicleToUpdate);

            _logger.LogInformation($"Se actualizó el vehiculo con id {request.VehicleId}");

            return vehicleToUpdate.VehicleId;
            
        }
    }
}
