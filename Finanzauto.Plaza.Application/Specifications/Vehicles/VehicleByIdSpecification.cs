using Finanzauto.Plaza.Domain;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Finanzauto.Plaza.Application.Specifications.Vehicles
{
    public class VehicleByIdSpecification : BaseSpecification<Vehicle>
    {
        public VehicleByIdSpecification(Guid Id) : base(v => v.VehicleId == Id)
        {
            AddInclude(v => v.Condition);
            AddInclude(v => v.TypeBodywork);
            AddInclude(v => v.TypeTransmission);
            AddInclude(v => v.Office);
            AddInclude(v => v.TypeFuel);
            AddInclude(v => v.Origin);
            AddInclude(v => v.StatusVehicle);
        }
    }
}
