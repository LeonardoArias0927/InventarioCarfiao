
using Finanzauto.Plaza.Application.Features.Shared.VMs;
using MediatR;
using Microsoft.AspNetCore.Http;
using System.ComponentModel.DataAnnotations;

namespace Finanzauto.Plaza.Application.Features.Images.Commands.UploadImages
{
    public class UploadImagesVehicleCommand : IRequest<ImageVehicleVM>
    {
        public Guid VehicleId { get; set; }
        public List<IFormFile> Files { get; set; }
    }
}
