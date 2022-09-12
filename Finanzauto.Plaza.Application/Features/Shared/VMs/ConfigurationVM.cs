using Finanzauto.Plaza.Domain.Common;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Finanzauto.Plaza.Application.Features.Shared.VMs
{
    public class ConfigurationVM : BaseDomainModel
    {
        public string Key { get; set; }
        public string Description { get; set; }
        public string Value { get; set; }
    }
}
