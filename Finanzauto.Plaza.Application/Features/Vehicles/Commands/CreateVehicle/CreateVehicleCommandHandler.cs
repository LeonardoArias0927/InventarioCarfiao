using AutoMapper;
using Finanzauto.Plaza.Application.Contracts.Persistence;
using Finanzauto.Plaza.Application.Exceptions;
using Finanzauto.Plaza.Application.Features.Configurations.Queries.GetConfigurationByKey;
using Finanzauto.Plaza.Application.Features.Shared.VMs;
using Finanzauto.Plaza.Application.Specifications.Vehicles;
using Finanzauto.Plaza.Domain;
using FluentValidation.Validators;
using MediatR;
using Microsoft.Extensions.Logging;
using Newtonsoft.Json;
using System.Collections.Generic;
using System.Net;
using System.Net.Http.Headers;
using System.Reflection;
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
            // LR | 16/12/2022
            request.StatusVehicleId = 2; //Disponible
            request.GrossValueInitial = request.GrossValue; 
            var spec = new VehiclesWithRelatedDataSpecification(new VehiclesWithRelatedDataSpecificationParams() { LicencePlate = request.LicencePlate });
            var vehicleExist = await _unitOfWork.Repository<Vehicle>().GetAllWithSpec(spec);

            if (vehicleExist.Any() && !string.IsNullOrEmpty(vehicleExist.FirstOrDefault(x => x.StatusVehicleId != 4).ModelId))
                throw new BadRequestException("Error: ya exite un vehiculo (no vendido) con esa placa");

            var vehicleEntity = _mapper.Map<Vehicle>(request);
            vehicleEntity.ActiveGPS = null;

            decimal percentage = Decimal.Parse(_mediator.Send(new GetConfigurationByKeyQuery("PorcentajeCuotaInicial")).Result.Value);
            percentage = percentage >= 1 ? percentage / 100 : percentage;
            int termDefault = _unitOfWork.Repository<Term>().GetAllAsync().Result.FirstOrDefault(x => x.Default == true).NumMonths;

            // LR | 21/10/2022 | Calculo cuota inicial
            vehicleEntity.InitialFee = (int?)Math.Round(request.GrossValue * percentage);
            vehicleEntity.LicencePlatePair = Int32.Parse(vehicleEntity.LicencePlate.Substring(vehicleEntity.LicencePlate.Length - 1, 1)) % 2 == 0 ? true : false;
            
            //Calculos
            var iva = Decimal.Parse(_mediator.Send(new GetConfigurationByKeyQuery("IvaRequest")).Result.Value);
            iva = iva > 1 ? iva / 100 : iva;
            var salaryMin = _mediator.Send(new GetConfigurationByKeyQuery("PorcentajeDelSalarioMinimo")).Result.Value;
            var primaMin = (Decimal.Parse(salaryMin.Split(",")[0]) * Decimal.Parse(salaryMin.Split(",")[1])) / 100;

            var percent = await _unitOfWork.Repository<PercentInsuranceVehicle>().GetAllAsync();
            if (percent == null)
                vehicleEntity.AddPercentInsuranceVH = 1;
            else
            {
                try { vehicleEntity.AddPercentInsuranceVH = percent.FirstOrDefault(x => x.CodeFasecolda == vehicleEntity.CodeFasecolda).Value; }
                catch { vehicleEntity.AddPercentInsuranceVH = 1;}   
            }

            vehicleEntity.CityCode = String.IsNullOrEmpty(vehicleEntity.CityCode) ? "11001" : vehicleEntity.CityCode;
            var zone = _unitOfWork.Repository<City>().GetAllAsync().Result.FirstOrDefault(x => x.Code == vehicleEntity.CityCode).Zone;
            zone = zone == 0 || zone == null ? 1 : zone;
            decimal rates = 0;
            
            try
            {
                rates = _unitOfWork.Repository<Rate>().GetAllAsync()
               .Result.FirstOrDefault(x => (Int32.Parse(vehicleEntity.Model) >= Int32.Parse(x.ModelMin) && Int32.Parse(vehicleEntity.Model) >= Int32.Parse(x.ModelMin))
                                      && x.ClassId.Split(",").Contains(vehicleEntity.ClassId) && x.Zone == zone).Percent;
            }
            catch
            {
                rates = _unitOfWork.Repository<Rate>().GetAllAsync()
               .Result.FirstOrDefault(x => (Int32.Parse(vehicleEntity.Model) >= Int32.Parse(x.ModelMin) && Int32.Parse(vehicleEntity.Model) >= Int32.Parse(x.ModelMin)) && x.Zone == zone).Percent;
            }
           
            PriceCalculatorVM priceCalculator = await new PriceCalculatorVM(_unitOfWork, _mediator).GetTotalValueVehicleAsync((decimal)vehicleEntity.GrossValue
                    , (int)vehicleEntity.InitialFee, termDefault, 0
                    , (decimal)vehicleEntity.BasicMaintenance, primaMin, rates, iva, (decimal)vehicleEntity.AddPercentInsuranceVH);

            vehicleEntity.RealValue = priceCalculator.RealValue;
            vehicleEntity.AddValues = priceCalculator.AddValues;
            vehicleEntity.MonthlyFee = priceCalculator.MonthlyFee;
            vehicleEntity.InsuraceFinancialProtection = priceCalculator.InsuraceFinancialProtection;
            vehicleEntity.AccidentInsurance = priceCalculator.AccidentInsurance;
            vehicleEntity.LifeInsurance = priceCalculator.LifeInsurance;
            vehicleEntity.UnlimitedWashes = priceCalculator.UnlimitedWashes;
            vehicleEntity.Term = priceCalculator.Term;
            vehicleEntity.VhInsurance = priceCalculator.VhInsurance;

            // LR | 21/10/2022 | Guarda
            var newVehicle = await _unitOfWork.Repository<Vehicle>().AddAsync(vehicleEntity);

            _logger.LogInformation($"El vehiculo con placa {newVehicle.LicencePlate} ha sido creado exitosamente.");

            return newVehicle.VehicleId;
        }
    }
}
