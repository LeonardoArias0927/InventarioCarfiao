using AutoMapper;
using AutoMapper.Features;
using Finanzauto.Plaza.Application.Contracts.Persistence;
using Finanzauto.Plaza.Application.Exceptions;
using Finanzauto.Plaza.Application.Features.Configurations.Queries.GetConfigurationByKey;
using Finanzauto.Plaza.Application.Features.Shared.VMs;
using Finanzauto.Plaza.Application.Features.Vehicles.Commands.UpdateVehicle;
using Finanzauto.Plaza.Domain;
using MediatR;
using Microsoft.Extensions.Logging;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Finanzauto.Plaza.Application.Features.Vehicles.Queries.GetVehiclePriceCalculator
{
    public class GetVehiclePriceCalculatorQueryHadler : IRequestHandler<GetVehiclePriceCalculatorQuery, PriceCalculatorVM>
    {
        private readonly IUnitOfWork _unitOfWork;
        private readonly IMediator _mediator;
        private readonly IMapper _mapper;
        private readonly ILogger<UpdateVehicleCommandHandler> _logger;

        public GetVehiclePriceCalculatorQueryHadler(IUnitOfWork unitOfWork, IMapper mapper, ILogger<UpdateVehicleCommandHandler> logger, IMediator mediator)
        {
            _unitOfWork = unitOfWork;
            _mapper = mapper;
            _logger = logger;
            _mediator = mediator;
        }

        public async Task<PriceCalculatorVM> Handle(GetVehiclePriceCalculatorQuery request, CancellationToken cancellationToken)
        {
            Vehicle vehicle = _unitOfWork.Repository<Vehicle>().GetByIdAsync(request.VehicleId).Result;
            PriceCalculatorVM priceCalculatorVM = new PriceCalculatorVM()
            {
                GrossValue = (decimal)vehicle.GrossValue,
                InitialFee = request.InitialFee,
                Remaining = (decimal)vehicle.GrossValue - request.InitialFee,
                Term = request.Term,
                AddPercentInsuranceVH = (decimal)vehicle.AddPercentInsuranceVH
            };

            var iva = Decimal.Parse(_mediator.Send(new GetConfigurationByKeyQuery("IvaRequest")).Result.Value);
            iva = iva > 1 ? iva / 100: iva;
            var SalaryMin = _mediator.Send(new GetConfigurationByKeyQuery("PorcentajeDelSalarioMinimo")).Result.Value;
            var PrimaMin = (Decimal.Parse(SalaryMin.Split(",")[0]) * Decimal.Parse(SalaryMin.Split(",")[1])) / 100;
            var zone = _unitOfWork.Repository<City>().GetAllAsync().Result.FirstOrDefault(x => x.Code == vehicle.CityCode).Zone;
            //LR | por defecto se coloca la zona 1 (bogotá, cundinamarca)
            zone = zone == 0 || zone == null ? 1 : zone;
            var rates = _unitOfWork.Repository<Rate>().GetAllAsync()
                .Result.FirstOrDefault(x => (Int32.Parse(vehicle.Model) >= Int32.Parse(x.ModelMin) && Int32.Parse(vehicle.Model) >= Int32.Parse(x.ModelMin))
                                       && x.ClassId.Split(",").Contains(vehicle.ClassId)
                                       && x.Zone == zone).Percent;

            PriceCalculatorVM priceCalculator = await new PriceCalculatorVM(_unitOfWork, _mediator).GetTotalValueVehicleAsync((decimal)vehicle.GrossValue, (int)request.InitialFee
                , request.Term, 0, vehicle.BasicMaintenance, PrimaMin, rates, iva, (decimal)vehicle.AddPercentInsuranceVH);

            priceCalculatorVM.RealValue = priceCalculator.RealValue;
            priceCalculatorVM.MonthlyFee = priceCalculator.MonthlyFee;
            priceCalculatorVM.Rate = priceCalculator.Rate;
            priceCalculatorVM.RateId = priceCalculator.RateId;
            priceCalculatorVM.InsuraceFinancialProtection = priceCalculator.InsuraceFinancialProtection;
            priceCalculatorVM.AccidentInsurance = priceCalculator.AccidentInsurance;
            priceCalculatorVM.LifeInsurance = priceCalculator.LifeInsurance;
            priceCalculatorVM.UnlimitedWashes = priceCalculator.UnlimitedWashes;
            priceCalculatorVM.VhInsurance = priceCalculator.VhInsurance;
            priceCalculatorVM.Term = priceCalculator.Term;
            priceCalculatorVM.AddPercentInsuranceVH = priceCalculator.AddPercentInsuranceVH;
            priceCalculatorVM.TotalInsurances = priceCalculator.TotalInsurances;
            var GPSValue = _unitOfWork.Repository<Feature>().GetAllAsync().Result.FirstOrDefault(x => x.Name.Contains("GPS")).Value;
            priceCalculatorVM.AddValues = ((decimal)(priceCalculator.UnlimitedWashes + vehicle.BasicMaintenance));
            priceCalculatorVM.Interest = priceCalculator.Interest;
            
            return priceCalculatorVM;

        }
    }
}
