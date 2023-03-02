using Finanzauto.Plaza.Application.Exceptions;
using Finanzauto.Plaza.Application.Features.Configurations.Queries.GetConfigurationByKey;
using Finanzauto.Plaza.Application.Features.Images.Commands.DeleteImage;
using Finanzauto.Plaza.Application.Features.Images.Commands.UploadImages;
using Finanzauto.Plaza.Application.Features.Images.Commands.UploadImagesDetailsRequests;
using Finanzauto.Plaza.Application.Features.Images.Queries.GetImagesByVehicleId;
using Finanzauto.Plaza.Application.Features.Shared.VMs;
using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.StaticFiles;
using IHostingEnvironment = Microsoft.AspNetCore.Hosting.IHostingEnvironment;
using System;
using _File =System.IO;
using System.IO;
using Microsoft.Graph;
using Directory = System.IO.Directory;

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

        private const string MimeType = "application/octet-stream";
        [HttpGet("GetFileImage/{fileName}")]
        public async Task<ActionResult<Object>> GetImageVehicle(string fileName, [FromHeader] string apiKey)
        {
            if (_apiKey != apiKey)
                throw new BadRequestException("apikey no valida.");

            var path = Path.Combine(Directory.GetCurrentDirectory(), "ImagesVehicle", fileName);
            bool fileExist = _File.File.Exists(path);
            if (!fileExist)
            {
                path = Path.Combine(Directory.GetCurrentDirectory(), "ImagesRequest", fileName);
                fileExist = _File.File.Exists(path);
                if (!fileExist)
                    throw new NotFoundException("No se encontró la imagen solicitada");
            }

            using (var stream = new FileStream(path, FileMode.Open))
            {
                if (stream == null) return NotFound();
                stream.Position = 0;
                new FileExtensionContentTypeProvider().TryGetContentType(stream.Name, out string? contentType);
                return PhysicalFile(path, contentType?? MimeType);
            }
        }

        [HttpPost("UploadImagesVehicle")]
#if !DEBUG
            [Authorize]
#endif
        public async Task<ActionResult<ImageVehicleVM>> UploadImagesVehicle([FromForm] UploadImagesVehicleCommand request)
        {
            var imageVehicle = await _mediator.Send(request);
            return Ok(imageVehicle);
        }

        [HttpPost("UploadImagesDetailRequest")]
#if !DEBUG
            [Authorize]
#endif
        public async Task<ActionResult<ImageVehicleVM>> UploadImagesDetailRequest([FromForm] UploadImagesDetailRequestCommand request)
        {
            var imageRequest = await _mediator.Send(request);
            return Ok(imageRequest);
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
