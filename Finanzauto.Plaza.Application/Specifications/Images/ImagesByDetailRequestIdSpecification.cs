using Finanzauto.Plaza.Domain;

namespace Finanzauto.Plaza.Application.Specifications.Images
{
    public class ImagesByDetailRequestIdSpecification : BaseSpecification<Image>
    {
        public ImagesByDetailRequestIdSpecification(int Id) : base(i => i.DetailRequestId == Id)
        {
        }
    }
}
