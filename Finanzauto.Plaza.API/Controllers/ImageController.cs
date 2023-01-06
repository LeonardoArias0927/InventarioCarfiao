using Finanzauto.Plaza.Application.Exceptions;
using Finanzauto.Plaza.Application.Features.Configurations.Queries.GetConfigurationByKey;
using Finanzauto.Plaza.Application.Features.Images.Commands.DeleteImage;
using Finanzauto.Plaza.Application.Features.Images.Commands.UploadImages;
using Finanzauto.Plaza.Application.Features.Images.Queries.GetImagesByVehicleId;
using Finanzauto.Plaza.Application.Features.Shared.VMs;
using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.StaticFiles;
using IHostingEnvironment = Microsoft.AspNetCore.Hosting.IHostingEnvironment;

namespace Finanzauto.Plaza.API.Controllers
{
    [ApiController]
    [Route("api/[Controller]")]
    public class ImageController : Controller
    {
        private readonly IMediator _mediator;
        private readonly string _apiKey;
        private readonly IHostingEnvironment _env;

        public ImageController(IMediator mediator, IHostingEnvironment env)
        {
            _mediator = mediator;
            _apiKey = _mediator.Send(new GetConfigurationByKeyQuery("ApiKey")).Result.Value;
            _env = env;
        }

        [HttpGet("{vehicleId}")]
        public async Task<ActionResult<List<ImageVM>>> GetImagesVehicle(Guid vehicleId, [FromHeader] string apiKey)
        {
            if (_apiKey != apiKey)
                throw new BadRequestException("apikey no valida.");
            return await _mediator.Send(new GetImagesByVehicleIdQuery(vehicleId));
        }

        [HttpGet("GetFileImageVehicle/{fileName}")]
        public async Task<ActionResult<List<ImageVM>>> GetImageVehicle(string fileName, [FromHeader] string apiKey)
        {
            if (_apiKey != apiKey)
                throw new BadRequestException("apikey no valida.");

            var path = Path.Combine(Directory.GetCurrentDirectory(), "ImagesVehicle", fileName);

            //var stream = new FileStream(path, FileMode.Open);
            //if (stream == null) return NotFound();
            //new FileExtensionContentTypeProvider().TryGetContentType(stream.Name, out string? contentType);
            //return new FileStreamResult(stream, contentType ?? "application/octet-stream");

            using (var stream = new FileStream(path, FileMode.Open))
            {
                if (stream == null) return NotFound();
                new FileExtensionContentTypeProvider().TryGetContentType(stream.Name, out string? contentType);
                return new FileStreamResult(stream, contentType ?? "application/octet-stream");
            }
        }

        [HttpPost("UploadImagesVehicle")]
#if !DEBUG
            [Authorize]
#endif
        public async Task<ActionResult<ImageVehicleVM>> UploadImagesVehicle([FromForm] UploadImagesCommand request)
        {
            var imageVehicle = await _mediator.Send(request);
            return Ok(imageVehicle);
        }

        [HttpDelete("{id}")]
#if !DEBUG
            [Authorize]
#endif
        public async Task<ActionResult<string>> DeleteImageVehicle(int id)
        {
            var command = new DeleteImageCommand(id);
            return await _mediator.Send(command);

        }
    }
}
