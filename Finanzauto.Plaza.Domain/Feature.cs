using Finanzauto.Plaza.Domain.Common;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Finanzauto.Plaza.Domain
{
    public class Feature : BaseDomainModel
    {

        [StringLength(250)]
        public string Name { get; set; }
        public decimal Value { get; set; }
        public bool IsPorcentage { get; set; }
        public bool Active { get; set; }
        public decimal? CalculationPeriod { get; set; }

    }
}
