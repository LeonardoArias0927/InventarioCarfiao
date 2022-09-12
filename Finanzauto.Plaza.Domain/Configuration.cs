using Finanzauto.Plaza.Domain.Common;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Finanzauto.Plaza.Domain
{
    public class Configuration : BaseDomainModel
    {
        [StringLength(300)]
        public string Key { get; set; }
        public string Description { get; set; }
        public string Value { get; set; }

    }
}
