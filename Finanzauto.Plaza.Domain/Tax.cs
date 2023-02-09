using Finanzauto.Plaza.Domain.Common;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Finanzauto.Plaza.Domain
{
    public class Tax : BaseDomainModel
    {
        public string Name { get; set; }
        public decimal? DefaultValue { get; set; }
        public decimal? MinValue { get; set; }
        public decimal? MaxValue { get; set; }
        public bool AddByDefault { get; set; }
        public bool Active { get; set; }
    }
}
