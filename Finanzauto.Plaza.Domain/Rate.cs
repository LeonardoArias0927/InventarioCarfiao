using Finanzauto.Plaza.Domain.Common;
using System.ComponentModel.DataAnnotations;

namespace Finanzauto.Plaza.Domain
{
    public class Rate : BaseDomainModel
    {
        public string ClassId { get; set; }
        public string ModelMin { get; set; }
        public string ModelMax { get; set; }
        public int Zone { get; set; }

        [Range(0, 9999999999999999.9999)]
        public decimal Percent { get; set; }
    }
}
