using Finanzauto.Plaza.Application.Features.Shared.VMs;
using MediatR;

namespace Finanzauto.Plaza.Application.Features.Vehicles.Queries.GetVehiclePriceCalculator
{
    public class GetVehiclePriceCalculatorQuery : IRequest<PriceCalculatorVM>
    {
        public decimal GrossValue { get; set; }
        public decimal InitialFee { get; set; }
        public decimal BasicMaintenance { get; set; }
        public decimal VhInsurance { get; set; }
        public int? Term { get; set; }
    }
}
