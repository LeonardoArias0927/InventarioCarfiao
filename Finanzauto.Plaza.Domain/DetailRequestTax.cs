using Finanzauto.Plaza.Domain.Common;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Finanzauto.Plaza.Domain
{
    public class DetailRequestTax : BaseDomainModel
    {
        public int DetailRequestId { get; set; }
        public int TaxId { get; set; }
        public decimal Value { get; set; }

        public virtual DetailRequest DetailRequest { get; set; }
        public virtual Tax Tax { get; set; }
    }
}
