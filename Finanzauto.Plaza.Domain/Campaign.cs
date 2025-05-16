using Finanzauto.Plaza.Domain.Common;

namespace Finanzauto.Plaza.Domain
{
    public class Campaign : BaseDomainModel
    {
        public string Name { get; set; }
        public string Slug { get; set; }
    }
}
