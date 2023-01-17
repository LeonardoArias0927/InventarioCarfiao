using Finanzauto.Plaza.Application.Features.Shared.VMs;
using MediatR;
using Microsoft.AspNetCore.Http;

namespace Finanzauto.Plaza.Application.Features.Images.Commands.UploadImagesDetailsRequests
{
    public class UploadImagesDetailRequestCommand : IRequest<ImageVehicleVM>
    {
        public int DetailRequestId { get; set; }
        public List<IFormFile> Files { get; set; }
    }
}
