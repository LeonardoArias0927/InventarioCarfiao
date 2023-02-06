using Finanzauto.Plaza.Domain.Common;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Finanzauto.Plaza.Domain
{
    public class City : BaseDomainModel
    {
        [StringLength(100, ErrorMessage = "The Name value cannot exceed 100 characters. ")]
        public string Name { get; set; }
        public string Code { get; set; }
        public int? Zone { get; set; }
    }
}
