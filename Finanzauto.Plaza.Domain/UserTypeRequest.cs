using Finanzauto.Plaza.Domain.Common;

namespace Finanzauto.Plaza.Domain
{
    public class UserTypeRequest : BaseDomainModel
    {
        public string UserId { get; set; }   
        public int TypeRequestId { get; set; }
        public virtual TypeRequest TypeRequest { get; set; }


    }
}
