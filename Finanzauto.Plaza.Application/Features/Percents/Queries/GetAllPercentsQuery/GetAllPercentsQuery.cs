using Finanzauto.Plaza.Application.Features.Shared.VMs;
using MediatR;

namespace Finanzauto.Plaza.Application.Features.Percents.Queries.GetAllPercentsQuery
{
    public class GetAllPercentsQuery : IRequest<List<PercentVM>>
    {
    }
}
