using Finanzauto.Plaza.Domain;

namespace Finanzauto.Plaza.Application.Specifications.Vehicles
{
    public class VehiclesWithRelatedDataCountingSpecification : BaseSpecification<Vehicle>
    {
        public VehiclesWithRelatedDataCountingSpecification(VehiclesWithRelatedDataSpecificationParams specificationParams) : base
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
                (!specificationParams.DateEntryTo.HasValue || (so.DateEntry.HasValue && so.DateEntry.Value.Date <= specificationParams.DateEntryTo.Value.Date))
           )
        { }
    }
}