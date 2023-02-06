using Finanzauto.Plaza.Application.Features.Shared.VMs;
using MediatR;

namespace Finanzauto.Plaza.Application.Features.Vehicles.Queries.GetVehiclePriceCalculator
{
    public class GetVehiclePriceCalculatorQuery : IRequest<PriceCalculatorVM>
    {
        public decimal InitialFee { get; set; }
        public Guid VehicleId { get; set; }
        public int? Term { get; set; }
    }
}
