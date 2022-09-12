using Finanzauto.Plaza.Domain.Common;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Finanzauto.Plaza.Domain
{
    public class VehicleFeature : BaseDomainModel
    {
        public int FeatureId { get; set; }
        public Guid VehicleId { get; set; }
        public virtual Feature Feature { get; set; }
        public virtual Vehicle Vehicle { get; set; }

    }
}
