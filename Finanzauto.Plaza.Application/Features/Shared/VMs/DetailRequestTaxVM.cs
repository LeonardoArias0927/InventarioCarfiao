using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Finanzauto.Plaza.Application.Features.Shared.VMs
{
    public class DetailRequestTaxVM
    {
        public int Id { get; set; }
        public int DetailRequestId { get; set; }
        public int TaxId { get; set; }
        public string Name { get; set; }
        public decimal Value { get; set; }
    }
}
