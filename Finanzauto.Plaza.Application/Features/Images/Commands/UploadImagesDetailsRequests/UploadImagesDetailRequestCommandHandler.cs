using Finanzauto.Plaza.Application.Contracts.Persistence;
using Finanzauto.Plaza.Application.Exceptions;
using Finanzauto.Plaza.Application.Features.Configurations.Queries.GetConfigurationByKey;
using Finanzauto.Plaza.Application.Features.Requests.Command.UpdateRequest;
using Finanzauto.Plaza.Application.Features.Shared.VMs;
using Finanzauto.Plaza.Application.Specifications.Images;
using Finanzauto.Plaza.Domain;
using MediatR;
using Microsoft.Extensions.Logging;

namespace Finanzauto.Plaza.Application.Features.Images.Commands.UploadImagesDetailsRequests
{
    public class UploadImagesDetailRequestCommandHandler : IRequestHandler<UploadImagesDetailRequestCommand, ImageVehicleVM>
    {
        private readonly IUnitOfWork _unitOfWork;
        private readonly ILogger<UpdateRequestCommandHandler> _logger;
        private readonly IMediator _mediator;
        private readonly string[] supportedTypes;
        private readonly int maxLength;
        private readonly string[] resolutionImg;
        public UploadImagesDetailRequestCommandHandler(IUnitOfWork unitOfWork, ILogger<UpdateRequestCommandHandler> logger, IMediator mediator)
        {
            _unitOfWork = unitOfWork;
            _logger = logger;
            _mediator = mediator;
            try
            {
                supportedTypes = mediator.Send(new GetConfigurationByKeyQuery("ExtensionsImageVehicle")).Result.Value.ToLower().Split(",");
                maxLength = Int32.Parse(mediator.Send(new GetConfigurationByKeyQuery("SizeImageVehicle")).Result.Value);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "La configuración de imágenes está incompleta o es inválida (ExtensionsImageVehicle / SizeImageVehicle).");
                throw new BadRequestException("La configuración de imágenes está incompleta o es inválida (ExtensionsImageVehicle / SizeImageVehicle).");
            }
        }

        public async Task<ImageVehicleVM> Handle(UploadImagesDetailRequestCommand request, CancellationToken cancellationToken)
        {
            ImageVehicleVM _images = new ImageVehicleVM();

            if (request.Files.Count == 0)
                throw new NotFoundException("No se encontraron imagenes para cargar");

            var RequestExists = await _unitOfWork.Repository<DetailRequest>().GetByIdAsync(request.DetailRequestId);
            if (RequestExists == null)
                throw new NotFoundException("No se encontró el Detail Request con ese id");

            var spec = new ImagesByDetailRequestIdSpecification(request.DetailRequestId);
            var imgsToRemove = await _unitOfWork.Repository<Image>().GetAllWithSpec(spec);

            List<Image> savedFiles = await _images.SaveFile(request.Files, "ImagesRequest", supportedTypes, maxLength, resolutionImg);

            var route = _mediator.Send(new GetConfigurationByKeyQuery("RouteImageRequest")).Result.Value;
            if (string.IsNullOrWhiteSpace(route))
                throw new BadRequestException("La llave de configuración RouteImageRequest no está definida o está vacía.");
            List<Image> images = savedFiles.AsEnumerable().Select(f => new Image
            {
                Name = f.Name,
                Route = route + "/" + f.Name,
                TypeFile = f.TypeFile,
                DetailRequestId = request.DetailRequestId,
                Order = f.Order
            }).ToList();

            await _unitOfWork.Repository<Image>().AddRangeAsync(images.ToArray());

            _logger.LogInformation($"Se actualizan ({images.Count}) imagenes del vehiculo {request.DetailRequestId}.");

            _unitOfWork.Repository<Image>().DeleteRangeAsync(imgsToRemove.ToArray());

            _logger.LogInformation($"Las ({imgsToRemove.Count}) imagenes del vehiculo {request.DetailRequestId} han sido eliminadas para actualización.");

            var isDeleted = _images.DeleteFiles(imgsToRemove.ToArray(), "ImagesRequest");
            if (!isDeleted)
                _images.DeleteFiles(imgsToRemove.ToArray(), "ImagesRequest");

            ImageVehicleVM imagesRequests = new ImageVehicleVM()
            {
                AmoundUploaded = savedFiles.Count,
                StatusUpload = true,
                Images = images
            };

            return imagesRequests;

        }
    }
}
