using Finanzauto.Plaza.API.Filters;
using Finanzauto.Plaza.Application.Exceptions;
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
        private readonly IHostingEnvironment _env;

        public ImageController(IMediator mediator, IHostingEnvironment env)
        {
            _mediator = mediator;
            _env = env;
        }

        [HttpGet("{vehicleId}")]
        [ApiKey]
        public async Task<ActionResult<List<ImageVM>>> GetImagesVehicle(Guid vehicleId)
        {
            return await _mediator.Send(new GetImagesByVehicleIdQuery(vehicleId));
        }

        private const string MimeType = "application/octet-stream";
        [HttpGet("GetFileImage/{fileName}")]
        [ApiKey]
        public async Task<ActionResult<Object>> GetImageVehicle(string fileName)
        {
            // Solo se acepta un nombre de archivo plano: sin rutas, "..", separadores ni rutas absolutas.
            if (string.IsNullOrWhiteSpace(fileName) || fileName != Path.GetFileName(fileName))
                throw new BadRequestException("Nombre de archivo inválido");

            var path = ResolveSafePath("ImagesVehicle", fileName) ?? ResolveSafePath("ImagesRequest", fileName);
            if (path == null)
                throw new NotFoundException("No se encontró la imagen solicitada");

            new FileExtensionContentTypeProvider().TryGetContentType(path, out string? contentType);
            return PhysicalFile(path, contentType ?? MimeType);
        }

        // Devuelve la ruta completa solo si existe y queda dentro de la carpeta base.
        private static string? ResolveSafePath(string folder, string fileName)
        {
            var baseDir = Path.GetFullPath(Path.Combine(Directory.GetCurrentDirectory(), folder)) + Path.DirectorySeparatorChar;
            var fullPath = Path.GetFullPath(Path.Combine(baseDir, fileName));
            return fullPath.StartsWith(baseDir, StringComparison.OrdinalIgnoreCase) && _File.File.Exists(fullPath)
                ? fullPath
                : null;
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
