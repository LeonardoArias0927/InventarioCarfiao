using Finanzauto.Plaza.Application.Features.Shared.VMs;
using MediatR;

namespace Finanzauto.Plaza.Application.Features.Alerts.Queries.GetModuleAlertsByRoleQuery
{
    public class GetTypeRequestAlertsByRoleQuery : IRequest<AlertVM>
    {
        public string RoleId { get; set; }

        public GetTypeRequestAlertsByRoleQuery(string id)
        {
            RoleId = String.IsNullOrEmpty(id) ? throw new ArgumentNullException(nameof(id)) : id;
        }
    }
}
