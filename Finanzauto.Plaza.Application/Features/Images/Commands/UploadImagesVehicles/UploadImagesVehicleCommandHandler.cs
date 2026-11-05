using Finanzauto.Plaza.Application.Contracts.Persistence;
using Finanzauto.Plaza.Application.Exceptions;
using Finanzauto.Plaza.Application.Features.Configurations.Queries.GetConfigurationByKey;
using Finanzauto.Plaza.Application.Features.Shared.VMs;
using Finanzauto.Plaza.Application.Features.Vehicles.Commands.UpdateVehicle;
using Finanzauto.Plaza.Application.Specifications.Images;
using Finanzauto.Plaza.Domain;
using MediatR;
using Microsoft.Extensions.Logging;
using Image = Finanzauto.Plaza.Domain.Image;

namespace Finanzauto.Plaza.Application.Features.Images.Commands.UploadImages
{
    public class UploadImagesVehicleCommandHandler : IRequestHandler<UploadImagesVehicleCommand, ImageVehicleVM>
    {
        private readonly IUnitOfWork _unitOfWork;
        private readonly ILogger<UpdateVehicleCommandHandler> _logger;
        private readonly IMediator _mediator;
        private readonly string[] supportedTypes;
        private readonly int maxLength;
        private readonly string[] resolutionImg;
        public UploadImagesVehicleCommandHandler(IUnitOfWork unitOfWork, ILogger<UpdateVehicleCommandHandler> logger, IMediator mediator)
        {
            _unitOfWork = unitOfWork;
            _logger = logger;
            _mediator = mediator;
            try
            {
                supportedTypes = _mediator.Send(new GetConfigurationByKeyQuery("ExtensionsImageVehicle")).Result.Value.ToLower().Split(",");
                maxLength = Int32.Parse(_mediator.Send(new GetConfigurationByKeyQuery("SizeImageVehicle")).Result.Value);
                resolutionImg = _mediator.Send(new GetConfigurationByKeyQuery("ResolucionImagenVehiculo")).Result.Value.ToLower().Split(",");
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "La configuración de imágenes de vehículos está incompleta o es inválida (ExtensionsImageVehicle / SizeImageVehicle / ResolucionImagenVehiculo).");
                throw new BadRequestException("La configuración de imágenes de vehículos está incompleta o es inválida (ExtensionsImageVehicle / SizeImageVehicle / ResolucionImagenVehiculo).");
            }
        }

        public async Task<ImageVehicleVM> Handle(UploadImagesVehicleCommand request, CancellationToken cancellationToken)
        {
            ImageVehicleVM _images = new ImageVehicleVM();

            if (request.Files.Count == 0)
                throw new NotFoundException("No se encontraron imagenes para cargar");

            var vehicleExists = await _unitOfWork.Repository<Vehicle>().GetByIdAsync(request.VehicleId);
            if (vehicleExists == null)
                throw new NotFoundException("No se encontró el vehiculo con ese id");

            var spec = new ImagesByVehicleIdSpecification(request.VehicleId);
            var imgsToRemove = await _unitOfWork.Repository<Image>().GetAllWithSpec(spec);

            List<Image> savedFiles = await _images.SaveFile(request.Files, "ImagesVehicle", supportedTypes, maxLength, resolutionImg);
            
            var route = _mediator.Send(new GetConfigurationByKeyQuery("RouteImageVehicle")).Result.Value;
            if (string.IsNullOrWhiteSpace(route))
                throw new BadRequestException("La llave de configuración RouteImageVehicle no está definida o está vacía.");
            List<Image> images = savedFiles.AsEnumerable().Select(f => new Image
            {
                Name = f.Name,
                Route = route + "/" + f.Name,
                TypeFile = f.TypeFile,
                VehicleId = request.VehicleId,
                Order = f.Order
            }).ToList();

            await _unitOfWork.Repository<Image>().AddRangeAsync(images.ToArray());

            _logger.LogInformation($"Se actualizan ({images.Count}) imagenes del vehiculo {request.VehicleId}.");

            _unitOfWork.Repository<Image>().DeleteRangeAsync(imgsToRemove.ToArray());

            _logger.LogInformation($"Las ({imgsToRemove.Count}) imagenes del vehiculo {request.VehicleId} han sido eliminadas para actualización.");

            var isDeleted = _images.DeleteFiles(imgsToRemove.ToArray(), "ImagesVehicle");
            if (!isDeleted)
                _images.DeleteFiles(imgsToRemove.ToArray(), "ImagesVehicle");

            ImageVehicleVM imagesVehicles = new ImageVehicleVM()
            {
                AmoundUploaded = savedFiles.Count,
                StatusUpload = true,
                Images = images
            };

            return imagesVehicles;

        }

       

        
    }
}
