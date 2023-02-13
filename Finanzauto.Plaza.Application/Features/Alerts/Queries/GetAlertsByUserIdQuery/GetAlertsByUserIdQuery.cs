using Finanzauto.Plaza.Application.Features.Shared.VMs;
using MediatR;

namespace Finanzauto.Plaza.Application.Features.Alerts.Queries.GetModuleAlertsByRoleQuery
{
    public class GetAlertsByUserIdQuery : IRequest<AlertVM>
    {
        public string UserAddresseeId { get; set; }

        public GetAlertsByUserIdQuery(string id)
        {
            UserAddresseeId = String.IsNullOrEmpty(id) ? throw new ArgumentNullException(nameof(id)) : id;
        }
    }
}
