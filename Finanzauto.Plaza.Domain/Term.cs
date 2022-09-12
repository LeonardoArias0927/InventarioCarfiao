using Finanzauto.Plaza.Domain.Common;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Finanzauto.Plaza.Domain
{
    public class Term : BaseDomainModel
    {
        [StringLength(50)]
        public string Name { get; set; }
        public int? NumDays { get; set; } 
    }
}
