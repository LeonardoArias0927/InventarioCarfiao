using Finanzauto.Plaza.Application.Features.Shared.VMs;
using MediatR;

namespace Finanzauto.Plaza.Application.Features.Vehicles.Commands.CreateVehicles
{
    public class CreateVehiclesCommand : IRequest<string>
    {
        public List<VehicleListVM> vehicles { get; set; }
    }
}
