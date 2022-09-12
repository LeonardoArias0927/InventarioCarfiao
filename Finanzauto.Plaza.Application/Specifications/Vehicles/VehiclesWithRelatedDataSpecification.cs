using Finanzauto.Plaza.Domain;

namespace Finanzauto.Plaza.Application.Specifications.Vehicles
{
    public class VehiclesWithRelatedDataSpecification : BaseSpecification<Vehicle>
    {
        public VehiclesWithRelatedDataSpecification(VehiclesWithRelatedDataSpecificationParams specificationParams) : base
            (
            so =>
                (!specificationParams.VehicleId.HasValue || so.VehicleId == specificationParams.VehicleId) &&
                (!specificationParams.CodeFasecolda.HasValue || so.CodeFasecolda == specificationParams.CodeFasecolda) &&
                (string.IsNullOrEmpty(specificationParams.LicencePlate) || so.LicencePlate == specificationParams.LicencePlate) &&
                (string.IsNullOrEmpty(specificationParams.BrandId) || so.BrandId == specificationParams.BrandId) &&
                (string.IsNullOrEmpty(specificationParams.ClassId) || so.ClassId == specificationParams.ClassId) &&
                (!specificationParams.LineId1.HasValue || so.LineId1 == specificationParams.LineId1) &&
                (!specificationParams.LineId2.HasValue || so.LineId2 == specificationParams.LineId2) &&
                (!specificationParams.LineId3.HasValue || so.LineId3 == specificationParams.LineId3) &&
                (string.IsNullOrEmpty(specificationParams.ModelId) || so.ModelId == specificationParams.ModelId) &&
                (!specificationParams.ServiceId.HasValue || so.ServiceId == specificationParams.ServiceId) &&
                (!specificationParams.ConditionId.HasValue || so.ConditionId == specificationParams.ConditionId) &&
                (!specificationParams.TypeFuelId.HasValue || so.TypeFuelId == specificationParams.TypeFuelId) &&
                (!specificationParams.OfficeId.HasValue || so.OfficeId == specificationParams.OfficeId) &&
                (!specificationParams.TypeTransmissionId.HasValue || so.TypeTransmissionId == specificationParams.TypeTransmissionId) &&
                (!specificationParams.StatusVehicleId.HasValue || so.StatusVehicleId == specificationParams.StatusVehicleId) &&
                (!specificationParams.TypeBodyworkId.HasValue || so.TypeBodyworkId == specificationParams.TypeBodyworkId)
            )
        {
            AddInclude(so => so.Condition);
            AddInclude(so => so.TypeBodywork);
            AddInclude(so => so.TypeTransmission);
            AddInclude(so => so.Office);
            AddInclude(so => so.TypeFuel);
            AddInclude(so => so.Origin);
            AddInclude(so => so.StatusVehicle);

            if (specificationParams.PagingEnable)
                ApplyPaging(specificationParams.PageSize * (specificationParams.PageIndex - 1), specificationParams.PageSize);

            if (!string.IsNullOrEmpty(specificationParams.Sort))
            {

                switch (specificationParams.Sort)
                {
                    case "licencePlateAsc":
                        AddOrderBy(so => so.LicencePlate);
                        break;
                    case "licencePlateDesc":
                        AddOrderByDescending(so => so.LicencePlate);
                        break;
                    case "conditionAsc":
                        AddOrderBy(so => so.Condition.Name);
                        break;
                    case "conditionDesc":
                        AddOrderByDescending(so => so.Condition.Name);
                        break;
                    case "typeFueldAsc":
                        AddOrderBy(so => so.TypeFuel.Name);
                        break;
                    case "typeFuelDesc":
                        AddOrderByDescending(so => so.TypeFuel.Name);
                        break;
                    case "officeAsc":
                        AddOrderBy(so => so.Office.Name);
                        break;
                    case "officeDesc":
                        AddOrderByDescending(so => so.Office.Name);
                        break;
                    case "typeTransmissionAsc":
                        AddOrderBy(so => so.TypeTransmission.Name);
                        break;
                    case "typeTransmissionDesc":
                        AddOrderByDescending(so => so.TypeTransmission.Name);
                        break;
                    case "typeBodyworkAsc":
                        AddOrderBy(so => so.TypeBodywork.Name);
                        break;
                    case "typeBodyworkDesc":
                        AddOrderByDescending(so => so.TypeBodywork.Name);
                        break;
                    case "OriginAsc":
                        AddOrderBy(so => so.Origin.Name);
                        break;
                    case "OriginDesc":
                        AddOrderByDescending(so => so.Origin.Name);
                        break;
                    case "ServiceAsc":
                        AddOrderBy(so => so.Service.Name);
                        break;
                    case "ServiceDesc":
                        AddOrderByDescending(so => so.Service.Name);
                        break;
                    default:
                        AddOrderBy(s => s.DateEntry);
                        break;
                }
                

            }
        }
    }
}
