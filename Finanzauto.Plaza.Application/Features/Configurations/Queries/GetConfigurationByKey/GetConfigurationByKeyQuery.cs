using Finanzauto.Plaza.Application.Features.Shared.VMs;
using MediatR;

namespace Finanzauto.Plaza.Application.Features.Configurations.Queries.GetConfigurationByKey
{
    public class GetConfigurationByKeyQuery : IRequest<ConfigurationVM>
    {
        public string key { get; set; }

        public GetConfigurationByKeyQuery(string key)
        {
            this.key = key;
        }
    }
}
