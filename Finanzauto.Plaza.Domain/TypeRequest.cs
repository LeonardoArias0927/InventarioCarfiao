using Finanzauto.Plaza.Domain.Common;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Finanzauto.Plaza.Domain
{
    public class TypeRequest : BaseDomainModel
    {
        [StringLength(100)]
        public string Name { get; set; }   
        public bool Active { get; set; }
        public virtual ICollection<TypeRequestAlert> TypeRequestAlerts { get; set; }

    }
}
