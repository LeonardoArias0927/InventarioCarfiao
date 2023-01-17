using Finanzauto.Plaza.Domain.Common;

namespace Finanzauto.Plaza.Domain
{
    public class TypeRequestAlert : BaseDomainModel
    {
        public string RoleId { get; set; }   
        public int TypeRequestId { get; set; }   
        public bool IsRead { get; set; }
        public virtual TypeRequest TypeRequest { get; set; }

    }
}
