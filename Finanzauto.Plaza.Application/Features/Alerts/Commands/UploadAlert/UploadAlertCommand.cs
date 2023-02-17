using Finanzauto.Plaza.Domain;
using MediatR;

namespace Finanzauto.Plaza.Application.Features.Alerts.Commands.UploadTypeRequestAlert
{
    public class UploadAlertCommand : IRequest<string>
    {
        public string UserSenderId { get; set; }
        public string UserAddresseeId { get; set; }
        public int RequestId { get; set; }
        public int TypeRequestId { get; set; }
        public bool IsRead { get; set; } = false;
    }
}
