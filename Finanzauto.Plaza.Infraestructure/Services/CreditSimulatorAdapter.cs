using AutoMapper;
using Finanzauto.Plaza.Application.Contracts.Services;
using Finanzauto.Plaza.Application.Extensions;
using Finanzauto.Plaza.Application.Features.Shared.VMs;
using Finanzauto.Plaza.Application.Models.Services.CreditSimulator;
using Finanzauto.Plaza.Application.Models.Services.CreditSimulator.Request;
using Finanzauto.Plaza.Application.Models.Services.CreditSimulator.Response;
using Finanzauto.Plaza.Domain;
using Microsoft.Extensions.Options;

namespace Finanzauto.Plaza.Infrastructure.Services
{
    public class CreditSimulatorAdapter : ICreditSimulatorAdapter
    {
        private readonly ICreditSimulatorService _creditSimulatorService;
        private readonly IMapper _mapper;
        private readonly CreditSimulatorSettings _creditSimulatorSettings;

        public CreditSimulatorAdapter(ICreditSimulatorService creditSimulatorService, IOptions<CreditSimulatorSettings> creditSimulatorSettings, IMapper mapper)
        {
            _creditSimulatorService = creditSimulatorService;
            _creditSimulatorSettings = creditSimulatorSettings.Value;
            _mapper = mapper;
        }

        public async Task<PriceCalculatorVM> CalculateVehiclePrices(Vehicle vehicle, decimal rates, int? initialFeeParam = null, int? termParam = null)
        {
            int term = _creditSimulatorSettings.DefaultTermValue;
            int initalFee = (int)(_creditSimulatorSettings.DefaultPercentageInitialFee * vehicle.GrossValue);
            
            if(termParam != null)
                term = (int)termParam;
            if(initialFeeParam != null)
                initalFee = (int)initialFeeParam;

            var financialValue = vehicle.GrossValue - initalFee;
            var gpsValue = _creditSimulatorSettings.GpsPlusValue * _creditSimulatorSettings.GpsPlusQuantity;
            var iva = _creditSimulatorSettings.Iva;
            var ivaValue = iva > 1 ? iva / 100 : iva;
            var primaMin = (decimal.Parse(_creditSimulatorSettings.MinWage.Split(",")[0]) * decimal.Parse(_creditSimulatorSettings.MinWage.Split(",")[1])) / 100;
            decimal vhInsurance = (decimal)((vehicle.GrossValue * rates * (iva)) * 12);
            vhInsurance = (decimal)((vhInsurance * (vehicle.AddPercentInsuranceVH / 100)) + vhInsurance);
            vhInsurance = vhInsurance < primaMin ? primaMin: (vhInsurance / 12);

            PriceCalculatorVM priceCalculatorVM = new PriceCalculatorVM()
            {
                GrossValue = (decimal)vehicle.GrossValue,
                InitialFee = initalFee,
                Remaining = (decimal)financialValue,
                Term = term,
                AddPercentInsuranceVH = vehicle.AddPercentInsuranceVH
            };

            var rate = await GetRate();

            var creditSimulatorRequest = _mapper.Map<CreditSimulatorRequest>(_creditSimulatorSettings);
            creditSimulatorRequest.VehicleValue = (double)vehicle.GrossValue;
            creditSimulatorRequest.FinancialValue = (double)financialValue;
            creditSimulatorRequest.Term = term;
            creditSimulatorRequest.Rate = rate;
            creditSimulatorRequest.GPSValue = gpsValue;
            creditSimulatorRequest.VehicleInsuranceValue = (double)vhInsurance;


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
