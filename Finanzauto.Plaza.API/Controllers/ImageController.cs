using Finanzauto.Plaza.Application.Features.Images.Commands.DeleteImage;
using Finanzauto.Plaza.Application.Features.Images.Commands.UploadImages;
using Finanzauto.Plaza.Application.Features.Images.Queries.GetImagesByVehicleId;
using Finanzauto.Plaza.Application.Features.Shared.VMs;
using Finanzauto.Plaza.Application.Features.Vehicles.Queries.GetVehicleById;
using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace Finanzauto.Plaza.API.Controllers
{
    [ApiController]
    [Route("api/[Controller]")]
#if !DEBUG
        [Authorize(Roles = "Administrator,Operator")]
#endif
    public class ImageController : Controller
    {
        private readonly IMediator _mediator;

        public ImageController(IMediator mediator)
        {
            _mediator = mediator;
        }

        [HttpGet("{vehicleId}")]
        public async Task<ActionResult<List<ImageVM>>> GetImagesVehicle(Guid vehicleId)
        {
            return await _mediator.Send(new GetImagesByVehicleIdQuery(vehicleId));
        }

        [HttpPost("UploadImagesVehicle")]
#if !DEBUG
            [Authorize(Roles = "Administrator")]
#endif
        public async Task<ActionResult<ImageVehicleVM>> UploadImagesVehicle([FromForm] UploadImagesCommand request)
        {
            var imageVehicle = await _mediator.Send(request);
            return Ok(imageVehicle);
        }

        [HttpDelete("{id}")]
#if !DEBUG
            [Authorize(Roles = "Administrator")]
#endif
        public async Task<ActionResult<string>> DeleteImageVehicle(int id)
        {
            var command = new DeleteImageCommand(id);
            return await _mediator.Send(command);

        }
    }
}
