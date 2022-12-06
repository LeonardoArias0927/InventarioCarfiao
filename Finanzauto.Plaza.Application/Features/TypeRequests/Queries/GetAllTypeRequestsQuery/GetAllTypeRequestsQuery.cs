using Finanzauto.Plaza.Application.Features.Shared.VMs;
using MediatR;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Finanzauto.Plaza.Application.Features.TypeRequests.Queries.GetAllTypeRequestsQuery
{
    public class GetAllTypeRequestsQuery : IRequest<List<TypeRequestVM>>
    {
    }
}
