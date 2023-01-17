using Finanzauto.Plaza.Domain.Common;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Finanzauto.Plaza.Domain
{
    public class Image : BaseDomainModel
    {
        public Guid? VehicleId { get; set; }
        public int? DetailRequestId { get; set; }

        [StringLength(250)]
        public string Name { get; set; }

        [StringLength(7)]
        public string TypeFile { get; set; } //png, jpg...

        [StringLength(500)]
        public string Route { get; set; }
        public int Order { get; set; }
        public Vehicle Vehicle { get; set; }    
        public DetailRequest DetailRequest { get; set; }    


    }
}
