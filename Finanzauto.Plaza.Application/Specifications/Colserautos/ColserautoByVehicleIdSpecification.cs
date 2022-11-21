using Finanzauto.Plaza.Domain;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Finanzauto.Plaza.Application.Specifications.Colserautos
{
    public class ColserautoByVehicleIdSpecification : BaseSpecification<ColserautoVehicle>
    {
        public ColserautoByVehicleIdSpecification(Guid Id) : base(i => i.VehicleId == Id)
        {
        }
    }
}
