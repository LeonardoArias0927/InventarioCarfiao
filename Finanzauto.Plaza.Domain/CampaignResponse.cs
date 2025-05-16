using Finanzauto.Plaza.Domain.Common;

namespace Finanzauto.Plaza.Domain
{
    public class CampaignResponse : BaseDomainModel
    {
        public string FullName { get; set; }
        public string PhoneNumber { get; set; }
        public string City { get; set; }
        public string Email { get; set; }
        public int CampaignId { get; set; }
        public virtual Campaign Campaign { get; set; }
    }
}
