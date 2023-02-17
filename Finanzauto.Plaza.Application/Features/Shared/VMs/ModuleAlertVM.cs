using Finanzauto.Plaza.Domain;

namespace Finanzauto.Plaza.Application.Features.Shared.VMs
{
    public class ModuleAlertVM
    {
        public string UserSenderId { get; set; }
        public string UserAddresseeId { get; set; }
        public int RequestId { get; set; }
        public int TypeRequestId { get; set; }
        public bool IsRead { get; set; }
    }

}
