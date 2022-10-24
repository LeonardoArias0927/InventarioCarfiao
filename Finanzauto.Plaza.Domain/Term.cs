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
        public int NumMonths { get; set; } 
        public bool Default { get; set; }
    }
}
