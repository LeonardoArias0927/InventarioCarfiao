using Finanzauto.Plaza.Application.Models.Services.CreditSimulator.Request;
using Finanzauto.Plaza.Application.Models.Services.CreditSimulator.Response;

namespace Finanzauto.Plaza.Application.Contracts.Services
{
    public interface ICreditSimulatorService
    {
        Task<CreditSimulationResponse> GetAmortizationPlan(CreditSimulatorRequest request);
        Task<IReadOnlyList<RatesResponse>> GetRates(RatesRequest request);
    }
}
