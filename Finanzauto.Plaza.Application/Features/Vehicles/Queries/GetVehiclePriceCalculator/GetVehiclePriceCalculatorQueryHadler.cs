using AutoMapper;
using AutoMapper.Features;
using Finanzauto.Plaza.Application.Contracts.Persistence;
using Finanzauto.Plaza.Application.Contracts.Services;
using Finanzauto.Plaza.Application.Exceptions;
using Finanzauto.Plaza.Application.Extensions;
using Finanzauto.Plaza.Application.Features.Configurations.Queries.GetConfigurationByKey;
using Finanzauto.Plaza.Application.Features.Shared.VMs;
using Finanzauto.Plaza.Application.Features.Vehicles.Commands.UpdateVehicle;
using Finanzauto.Plaza.Application.Models.Services.CreditSimulator;
using Finanzauto.Plaza.Application.Models.Services.CreditSimulator.Request;
using Finanzauto.Plaza.Application.Models.Services.CreditSimulator.Response;
using Finanzauto.Plaza.Domain;
using MediatR;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Options;
using System;
using System.Collections.Generic;
using System.Globalization;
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
        private readonly ICreditSimulatorService _creditSimulatorService;
        private readonly CreditSimulatorSettings _creditSimulatorSettings;

        public GetVehiclePriceCalculatorQueryHadler(IUnitOfWork unitOfWork, IMapper mapper, ILogger<UpdateVehicleCommandHandler> logger, IMediator mediator, ICreditSimulatorService creditSimulatorService, IOptions<CreditSimulatorSettings> creditSimulatorSettings)
        {
            _unitOfWork = unitOfWork;
            _mapper = mapper;
            _logger = logger;
            _mediator = mediator;
            _creditSimulatorService = creditSimulatorService;
            _creditSimulatorSettings = creditSimulatorSettings.Value;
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

            var rate = await GetRate();
            var financialValue = vehicle.GrossValue - request.InitialFee;
            var gpsValue = _creditSimulatorSettings.GpsPlusValue * _creditSimulatorSettings.GpsPlusQuantity;

            var creditSimulatorRequest = _mapper.Map<CreditSimulatorRequest>(_creditSimulatorSettings);
            creditSimulatorRequest.VehicleValue = (double)vehicle.GrossValue;
            creditSimulatorRequest.FinancialValue = (double)financialValue;
            creditSimulatorRequest.Term = (int)request.Term;
            creditSimulatorRequest.Rate = rate;
            creditSimulatorRequest.GPSValue = gpsValue;

            var creditSimulatorResponse = await _creditSimulatorService.GetAmortizationPlan(creditSimulatorRequest);
            var firstMonthAmortization = creditSimulatorResponse.Amortizations.FirstOrDefault(a => a.QuotaNumber == 1);
            var totalInsuraces = GetTotalInsurances(creditSimulatorResponse.Resume, firstMonthAmortization);

            priceCalculatorVM.RealValue = creditSimulatorResponse.Resume.TotalDebt.ToDecimal();
            priceCalculatorVM.MonthlyFee = firstMonthAmortization.QuotaTotalValue.ToDecimal() + firstMonthAmortization.InterestValue.ToDecimal();
            priceCalculatorVM.Rate = (decimal)rate;
            priceCalculatorVM.RateId = _creditSimulatorSettings.Category;
            priceCalculatorVM.AccidentInsurance = creditSimulatorResponse.Resume.MetLifeInsuranceValue.ToDecimal();
            priceCalculatorVM.LifeInsurance = creditSimulatorResponse.Resume.LifeInsuranceValue.ToDecimal();
            priceCalculatorVM.VhInsurance = creditSimulatorResponse.Resume.VehicleInsuranceValue.ToDecimal();
            priceCalculatorVM.TotalInsurances = totalInsuraces;   
            priceCalculatorVM.Interest = creditSimulatorResponse.Resume.TotalInterest.ToDecimal();
            priceCalculatorVM.AddValues = totalInsuraces + firstMonthAmortization.AsisyaAssistanceValue.ToDecimal();

            return priceCalculatorVM;
        }

        private async Task<double> GetRate()
        {
            var ratesRequest = new RatesRequest
            {
                Key = _creditSimulatorSettings.RatesKey,
            };
            var rates = await _creditSimulatorService.GetRates(ratesRequest);
            return rates.Where(r => r.Code == _creditSimulatorSettings.Category).Select(r => r.Rate).FirstOrDefault();
        }

        private decimal GetTotalInsurances(CreditSimulationResumeResponse resume, CreditSimulationAmortizationResponse firstMonthAmortization)
            => resume.MetLifeInsuranceValue.ToDecimal() + resume.LifeInsuranceValue.ToDecimal() + resume.VehicleInsuranceValue.ToDecimal()
                + firstMonthAmortization.CancerInsuranceValue.ToDecimal() + firstMonthAmortization.UnemploymentInsuranceValue.ToDecimal();
    }
}
