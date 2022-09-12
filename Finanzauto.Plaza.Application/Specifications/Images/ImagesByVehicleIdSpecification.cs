using Finanzauto.Plaza.Domain;

namespace Finanzauto.Plaza.Application.Specifications.Images
{
    public class ImagesByVehicleIdSpecification : BaseSpecification<Image>
    {
        public ImagesByVehicleIdSpecification(Guid Id) : base(i => i.VehicleId == Id)
        {
        }
    }
}
