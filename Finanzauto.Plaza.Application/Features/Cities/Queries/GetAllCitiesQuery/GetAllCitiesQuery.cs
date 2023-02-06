using Finanzauto.Plaza.Application.Features.Shared.VMs;
using MediatR;

namespace Finanzauto.Plaza.Application.Features.Cities.Queries.GetAllCitiesQuery
{
    public class GetAllCitiesQuery : IRequest<List<CityVM>>
    {
    }
}
