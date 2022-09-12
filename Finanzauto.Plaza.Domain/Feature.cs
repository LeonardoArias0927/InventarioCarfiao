using Finanzauto.Plaza.Domain.Common;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Finanzauto.Plaza.Domain
{
    public class Feature : BaseDomainModel
    {
        public int TypeFeatureId { get; set; }

        [StringLength(350)]
        public string Description { get; set; }
        public virtual TypeFeature TypeFeature { get; set; }
        public virtual ICollection<VehicleFeature>? VehicleFeatures { get; set; }

    }
}
