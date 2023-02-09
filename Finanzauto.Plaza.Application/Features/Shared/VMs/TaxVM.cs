using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Finanzauto.Plaza.Application.Features.Shared.VMs
{
    public class TaxVM
    {
        public int Id { get; set; }
        public string Name { get; set; }
        public decimal? DefaultValue { get; set; }
        public decimal? MinValue { get; set; }
        public decimal? MaxValue { get; set; }
        public bool AddByDefault { get; set; }
        public bool Active { get; set; }
    }
}
