using Finanzauto.Plaza.Domain;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Finanzauto.Plaza.Application.Specifications.Vehicles
{
    internal class VehiclesWithRelatedDataForCountingSpecification : BaseSpecification<Vehicle>
    {
        public VehiclesWithRelatedDataForCountingSpecification(VehiclesWithRelatedDataSpecificationParams specificationParams) : base
            (
                so =>
                (!specificationParams.VehicleId.HasValue || so.VehicleId == specificationParams.VehicleId) &&
                (string.IsNullOrEmpty(specificationParams.LicencePlate) || so.LicencePlate == specificationParams.LicencePlate) &&
                (string.IsNullOrEmpty(specificationParams.BrandId) || so.BrandId == specificationParams.BrandId) &&
                (string.IsNullOrEmpty(specificationParams.ClassId) || so.ClassId == specificationParams.ClassId) &&
                (!specificationParams.LineId1.HasValue || so.LineId1 == specificationParams.LineId1) &&
                (!specificationParams.LineId2.HasValue || so.LineId2 == specificationParams.LineId2) &&
                (!specificationParams.LineId3.HasValue || so.LineId3 == specificationParams.LineId3) &&
                (string.IsNullOrEmpty(specificationParams.ModelId) || so.ModelId == specificationParams.ModelId) &&
                (!specificationParams.ConditionId.HasValue || so.ConditionId == specificationParams.ConditionId) &&
                (!specificationParams.TypeFuelId.HasValue || so.TypeFuelId == specificationParams.TypeFuelId) &&
                (!specificationParams.OfficeId.HasValue || so.OfficeId == specificationParams.OfficeId) &&
                (!specificationParams.TypeTransmissionId.HasValue || so.TypeTransmissionId == specificationParams.TypeTransmissionId) &&
                (!specificationParams.StatusVehicleId.HasValue || so.StatusVehicleId == specificationParams.StatusVehicleId) &&
                (!specificationParams.TypeBodyworkId.HasValue || so.TypeBodyworkId == specificationParams.TypeBodyworkId)
            )
        { 
        }
    }
}
