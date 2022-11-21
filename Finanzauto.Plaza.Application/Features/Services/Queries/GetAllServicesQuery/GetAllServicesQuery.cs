using Finanzauto.Plaza.Application.Features.Shared.VMs;
using MediatR;

namespace Finanzauto.Plaza.Application.Features.Services.Queries.GetAllServicesQuery
{
    public class GetAllServicesQuery : IRequest<List<ServiceVM>>
    {
    }
}
