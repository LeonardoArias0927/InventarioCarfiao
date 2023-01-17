using MediatR;

namespace Finanzauto.Plaza.Application.Features.Alerts.Commands.UploadTypeRequestAlert
{
    public class UploadTypeRequestAlertCommand : IRequest<string>
    {
        public int TypeRequestId { get; set; }
        public string RoleId { get; set; }
        public bool IsRead {get; set;}
    }
}
