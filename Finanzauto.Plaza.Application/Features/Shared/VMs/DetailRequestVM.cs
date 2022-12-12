using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Finanzauto.Plaza.Application.Features.Shared.VMs
{
    public class DetailRequestVM
    {
        public int Id { get; set; }
        public int RequestId { get; set; }
        public string Description { get; set; }
        public decimal? Value { get; set; }
        public bool? Acepted { get; set; }
        public DateTime? CreatedDate { get; set; }
        public List<ObservationVM>? Observations { get; set; }
    }
}
