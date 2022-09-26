using Finanzauto.Plaza.Application.Exceptions;
using Finanzauto.Plaza.Application.Features.Configurations.Queries.GetConfigurationByKey;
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
    public class ImageController : Controller
    {
        private readonly IMediator _mediator;
        private readonly string _apiKey;

        public ImageController(IMediator mediator)
        {
            _mediator = mediator;
            _apiKey = _mediator.Send(new GetConfigurationByKeyQuery("ApiKey")).Result.Value;
        }

        [HttpGet("{vehicleId}")]
        public async Task<ActionResult<List<ImageVM>>> GetImagesVehicle(Guid vehicleId, [FromHeader] string apiKey)
        {
            if (_apiKey != apiKey)
                throw new BadRequestException("apikey no valida.");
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
