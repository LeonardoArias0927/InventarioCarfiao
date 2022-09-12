using Finanzauto.Plaza.Domain.Common;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Finanzauto.Plaza.Domain
{
    public class Office : BaseDomainModel
    {
        [StringLength(250)]
        public string Name { get; set; }
        public int CityId { get; set; }
        public virtual City City { get; set; }

    }
}
