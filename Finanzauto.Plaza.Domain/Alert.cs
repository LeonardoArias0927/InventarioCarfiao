using Finanzauto.Plaza.Domain.Common;

namespace Finanzauto.Plaza.Domain
{
    public class Alert : BaseDomainModel
    {
        public string UserSenderId { get; set; }   
        public string UserAddresseeId { get; set; }   
        public int RequestId { get; set; }   
        public int TypeRequestId { get; set; }   
        public bool IsRead { get; set; }
        public virtual Request Request { get; set; }

    }
}
