using Finanzauto.Plaza.Application.Features.Shared.VMs;
using Finanzauto.Plaza.Application.Features.Vehicles.Queries.GetVehiclePriceCalculator;
using Finanzauto.Plaza.Domain;

namespace Finanzauto.Plaza.Application.Contracts.Services
{
    public interface ICreditSimulatorAdapter
    {
        Task<PriceCalculatorVM> CalculateVehiclePrices(Vehicle vehicle, decimal rates, int? initialFee = null, int? term = null);
    }
}
