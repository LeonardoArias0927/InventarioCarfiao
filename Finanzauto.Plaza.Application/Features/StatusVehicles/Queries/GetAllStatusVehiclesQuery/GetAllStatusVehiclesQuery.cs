using Finanzauto.Plaza.Application.Features.Shared.VMs;
using MediatR;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Finanzauto.Plaza.Application.Features.StatusVehicles.GetAllStatusVehiclesQuery
{
    public class GetAllStatusVehiclesQuery : IRequest<List<StatusVehicleVM>>
    {
    }
}
