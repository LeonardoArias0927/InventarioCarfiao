using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Finanzauto.Plaza.Application.Features.Shared.VMs
{
    public class FeatureVM
    {
        public int Id { get; set; }
        [StringLength(250)]
        public string Name { get; set; }
        public decimal Value { get; set; }
        public bool IsPorcentage { get; set; }
        public decimal? CalculationPeriod { get; set; }
    }
}
