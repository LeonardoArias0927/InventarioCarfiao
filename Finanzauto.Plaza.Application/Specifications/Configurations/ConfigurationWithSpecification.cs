using Finanzauto.Plaza.Domain;

namespace Finanzauto.Plaza.Application.Specifications.Configurations
{
    public class ConfigurationWithSpecification : BaseSpecification<Configuration>
    {
        public ConfigurationWithSpecification(string key) : base(c => c.Key == key)
        {
        }
    }
}
