using System.Collections.Immutable;

using Finanzauto.Plaza.Domain;

namespace Finanzauto.Plaza.Application.Specifications.Vehicles
{
    public class VehiclesWithRelatedDataSpecification : BaseSpecification<Vehicle>
    {
        public VehiclesWithRelatedDataSpecification(VehiclesWithRelatedDataSpecificationParams specificationParams) : base
            (
            so =>
                (
                    (string.IsNullOrEmpty(specificationParams.Search) || so.LicencePlate.Contains(specificationParams.Search)) ||
                    (string.IsNullOrEmpty(specificationParams.Search) || so.Class.Contains(specificationParams.Search)) ||
                    (string.IsNullOrEmpty(specificationParams.Search) || so.Model.Contains(specificationParams.Search)) ||
                    (string.IsNullOrEmpty(specificationParams.Search) || so.Origin.Name.Contains(specificationParams.Search)) ||
                    (string.IsNullOrEmpty(specificationParams.Search) || so.MainColor.Contains(specificationParams.Search)) ||
                    (string.IsNullOrEmpty(specificationParams.Search) || so.SecondaryColor.Contains(specificationParams.Search)) ||
                    (string.IsNullOrEmpty(specificationParams.Search) || so.Brand.Contains(specificationParams.Search))
                ) &&
                (!specificationParams.VehicleId.HasValue || so.VehicleId == specificationParams.VehicleId) &&
                (!specificationParams.VehicleIdExclude.HasValue || so.VehicleId != specificationParams.VehicleIdExclude) &&
                (string.IsNullOrEmpty(specificationParams.CodeFasecolda) || so.CodeFasecolda == specificationParams.CodeFasecolda) &&
                (string.IsNullOrEmpty(specificationParams.LicencePlate) || so.LicencePlate == specificationParams.LicencePlate) &&
                (!specificationParams.LicencePlatesExclude.Any() || !specificationParams.LicencePlatesExclude.Contains(so.LicencePlate)) &&
                (string.IsNullOrEmpty(specificationParams.BrandId) || so.BrandId == specificationParams.BrandId) &&
                (string.IsNullOrEmpty(specificationParams.Brand) || so.Brand == specificationParams.Brand) &&
                (string.IsNullOrEmpty(specificationParams.ClassId) || so.ClassId == specificationParams.ClassId) &&
                (string.IsNullOrEmpty(specificationParams.ClassName) || so.Class == specificationParams.ClassName) &&
                (!specificationParams.ClassIds.Any() || specificationParams.ClassIds.Contains(so.ClassId)) &&
                (!specificationParams.LineId.HasValue || so.LineId == specificationParams.LineId) &&
                (string.IsNullOrEmpty(specificationParams.ModelId) || so.ModelId == specificationParams.ModelId) &&
                (!specificationParams.StatusVehicleIds.Any() || (so.StatusVehicleId.HasValue && specificationParams.StatusVehicleIds.Contains(so.StatusVehicleId.Value))) &&
                (string.IsNullOrEmpty(specificationParams.Origin) || so.Origin.Name == specificationParams.Origin) &&
                (!specificationParams.ServiceId.HasValue || so.ServiceId == specificationParams.ServiceId) &&
                (!specificationParams.ConditionId.HasValue || so.ConditionId == specificationParams.ConditionId) &&
                (!specificationParams.TypeFuelId.HasValue || so.TypeFuelId == specificationParams.TypeFuelId) &&
                (!specificationParams.OfficeId.HasValue || so.OfficeId == specificationParams.OfficeId) &&
                (!specificationParams.TypeTransmissionId.HasValue || so.TypeTransmissionId == specificationParams.TypeTransmissionId) &&
                (!specificationParams.StatusVehicleId.HasValue || so.StatusVehicleId == specificationParams.StatusVehicleId) &&
                (!specificationParams.TypeBodyworkId.HasValue || so.TypeBodyworkId == specificationParams.TypeBodyworkId) &&
                (!specificationParams.PriceMin.HasValue || so.RealValue >= specificationParams.PriceMin) &&
                (!specificationParams.PriceMax.HasValue || so.RealValue <= specificationParams.PriceMax) &&
                (!specificationParams.FeeMin.HasValue || so.MonthlyFee >= specificationParams.FeeMin) &&
                (!specificationParams.FeeMax.HasValue || so.MonthlyFee <= specificationParams.FeeMax) &&
                (!specificationParams.MileageMin.HasValue || so.Mileage >= specificationParams.MileageMin) &&
                (!specificationParams.MileageMax.HasValue || so.Mileage <= specificationParams.MileageMax) &&
                (!specificationParams.InitialFee.HasValue || so.InitialFee <= specificationParams.InitialFee) &&
                (!specificationParams.HasPurchasePrice || (so.PurchasePrice.HasValue && so.PurchasePrice.Value > 0)) &&
                (!specificationParams.TypeTractionId.HasValue || so.TypeTractionId == specificationParams.TypeTractionId) &&
                (!specificationParams.LicencePlatePair.HasValue || so.LicencePlatePair == specificationParams.LicencePlatePair) &&
                (!specificationParams.DateEntry.HasValue || (so.DateEntry.HasValue && so.DateEntry.Value.Date == specificationParams.DateEntry.Value.Date)) &&
                (!specificationParams.DateEntryFrom.HasValue || (so.DateEntry.HasValue && so.DateEntry.Value.Date >= specificationParams.DateEntryFrom.Value.Date)) &&
                (!specificationParams.DateEntryTo.HasValue || (so.DateEntry.HasValue && so.DateEntry.Value.Date <= specificationParams.DateEntryTo.Value.Date)) &&
                (!specificationParams.WithPrice.HasValue || (specificationParams.WithPrice == true && so.PurchasePrice != null))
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
                    case "DateEntryDesc":
                        AddOrderByDescending(s => s.DateEntry);
                        break;
                    case "MileageAsc":
                        AddOrderBy(s => s.Mileage);
                        break;
                    case "MileageDesc":
                        AddOrderByDescending(s => s.Mileage);
                        break;
                    case "MonthlyFeeAsc":
                        AddOrderBy(s => s.MonthlyFee);
                        break;
                    case "MonthlyFeeDesc":
                        AddOrderByDescending(s => s.MonthlyFee);
                        break;
                    case "CreatedDateAsc":
                        AddOrderBy(s => s.CreatedDate);
                        break;
                    case "CreatedDateDesc":
                        AddOrderByDescending(s => s.CreatedDate);
                        break;
                    default:
                        AddOrderByDescending(s => s.CreatedDate);
                        break;
                }
            }
            else
            {
                AddOrderByDescending(s => s.CreatedDate);
            }
        }
    }
}