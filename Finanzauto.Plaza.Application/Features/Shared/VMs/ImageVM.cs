

using Finanzauto.Plaza.Application.Exceptions;
using Finanzauto.Plaza.Domain.Common;
using Microsoft.AspNetCore.Http;

namespace Finanzauto.Plaza.Application.Features.Shared.VMs
{
    public class ImageVM : BaseDomainModel
    {
        public Guid? VehicleId { get; set; }
        public int? RequestId { get; set; }
        public string Name { get; set; }
        public string TypeFile { get; set; } //png, jpg...
        public string Route { get; set; }
        public int Order { get; set; }

    }
}
