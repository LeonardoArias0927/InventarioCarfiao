using Finanzauto.Plaza.Domain.Common;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Finanzauto.Plaza.Domain
{
    public class DetailRequest : BaseDomainModel
    {
        public int RequestId { get; set; }   
        public int? TypeEstimateId { get; set; }
        public string Description { get; set; }
        public decimal? Value { get; set; }
        public bool? Acepted { get; set; }
        public DateTime? StartDate { get; set; }
        public DateTime? EndDate { get; set; }
        public virtual Request Request { get; set; }
        public virtual TypeEstimate TypeEstimate { get; set; }
    }
}
