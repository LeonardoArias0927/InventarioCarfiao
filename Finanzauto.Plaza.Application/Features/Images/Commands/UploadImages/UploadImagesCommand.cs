
using Finanzauto.Plaza.Application.Features.Shared.VMs;
using MediatR;
using Microsoft.AspNetCore.Http;

namespace Finanzauto.Plaza.Application.Features.Images.Commands.UploadImages
{
    public class UploadImagesCommand : IRequest<ImageVehicleVM>
    {
        public Guid VehicleId { get; set; }
        public List<IFormFile> Files { get; set; }
    }
}
