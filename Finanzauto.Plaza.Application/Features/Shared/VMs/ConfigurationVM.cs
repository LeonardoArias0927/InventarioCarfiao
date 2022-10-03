using Finanzauto.Plaza.Domain.Common;

namespace Finanzauto.Plaza.Application.Features.Shared.VMs
{
    public class ConfigurationVM : BaseDomainModel
    {
        public string Key { get; set; }
        public string Description { get; set; }
        public string Value { get; set; }
    }
}
