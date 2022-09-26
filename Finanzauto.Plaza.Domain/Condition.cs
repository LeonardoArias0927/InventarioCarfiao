using Finanzauto.Plaza.Domain.Common;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Finanzauto.Plaza.Domain
{
    public class Condition : BaseDomainModel
    {

        [StringLength(100)]
        public string Name { get; set; }
       
        [StringLength(1)]
        public string Code { get; set; }    
    }
}
