
using AutoMapper;
using Finanzauto.Plaza.Application.Contracts.Persistence;
using Finanzauto.Plaza.Application.Exceptions;
using Finanzauto.Plaza.Application.Features.Configurations.Queries.GetConfigurationByKey;
using Finanzauto.Plaza.Application.Features.Shared.VMs;
using Finanzauto.Plaza.Application.Features.Vehicles.Commands.UpdateVehicle;
using Finanzauto.Plaza.Application.Specifications.Images;
using Finanzauto.Plaza.Application.Specifications.Vehicles;
using Finanzauto.Plaza.Domain;
using MediatR;
using Microsoft.AspNetCore.Http;
using Microsoft.Extensions.Logging;
using System.Collections.Generic;
using System.IO;
using Image = Finanzauto.Plaza.Domain.Image;

namespace Finanzauto.Plaza.Application.Features.Images.Commands.UploadImages
{
    public class UploadImagesCommandHandler : IRequestHandler<UploadImagesCommand, ImageVehicleVM>
    {
        private readonly IUnitOfWork _unitOfWork;
        private readonly ILogger<UpdateVehicleCommandHandler> _logger;
        private readonly IMediator _mediator;

        public UploadImagesCommandHandler(IUnitOfWork unitOfWork, ILogger<UpdateVehicleCommandHandler> logger, IMediator mediator)
        {
            _unitOfWork = unitOfWork;
            _logger = logger;
            _mediator = mediator;
        }

        public async Task<ImageVehicleVM> Handle(UploadImagesCommand request, CancellationToken cancellationToken)
        {
            if (request.Files.Count == 0)
                throw new NotFoundException("No se encontraron imagenes para cargar");
            

            var spec = new ImagesByVehicleIdSpecification(request.VehicleId);
            var imgsToRemove = await _unitOfWork.Repository<Image>().GetAllWithSpec(spec);
                               _unitOfWork.Repository<Image>().DeleteRangeAsync(imgsToRemove.ToArray());
                                DeleteFiles(imgsToRemove.ToArray());

            _logger.LogInformation($"Las ({imgsToRemove.Count}) imagenes del vehiculo {request.VehicleId} han sido eliminadas para actualización.");

            var supportedTypes = new[] { "png", "jpg"};
            List<Image> savedFiles = await SaveFile(request.Files);
            foreach (var file in savedFiles) {
                if (!supportedTypes.Contains(file.TypeFile))
                    throw new BadRequestException("Tipo de archivo no valido. Solo se admite (png,jpg,png)");
            }
            
            var route = _mediator.Send(new GetConfigurationByKeyQuery("RouteImageVehicle")).Result.Value;
            List<Image> images = savedFiles.AsEnumerable().Select(f => new Image
            {
                Name = f.Name,
                Route = route + "/" + f.Name,
                TypeFile = f.TypeFile,
                VehicleId = request.VehicleId,
                Order = f.Order
            }).ToList();

            var _newImage = await _unitOfWork.Repository<Image>().AddRangeAsync(images.ToArray());

            _logger.LogInformation($"Se actualizan ({images.Count}) imagenes del vehiculo {request.VehicleId}.");

            ImageVehicleVM imagesVehicles = new ImageVehicleVM()
            {
                AmoundUploaded = savedFiles.Count,
                StatusUpload = true,
                Images = images
            };

            return imagesVehicles;

        }

        public async Task<List<Image>> SaveFile(List<IFormFile> files)
        {
            List<Image> images = new List<Image>(); 
            try
            {
                string path = Path.GetFullPath(Path.Combine(Environment.CurrentDirectory, "ImagesVehicle"));
                if (!Directory.Exists(path)) Directory.CreateDirectory(path);
                int count = 1;
                foreach (IFormFile file in files)
                {
                    if (file.Length > 0)
                    {
                        var fileName = GetFileName(file);
                        using (var fileStream = new FileStream(Path.Combine(path, fileName.Item1), FileMode.Create))
                        {
                            await file.CopyToAsync(fileStream);
                        }

                        Image image = new Image()
                        {
                            Name = fileName.Item1,
                            TypeFile = fileName.Item2,
                            Order = count
                        };

                        images.Add(image);
                        count++;
                    }
                    else
                    {
                        return new List<Image>();
                    }
                }
                return images;
            }
            catch (Exception ex)
            {
                throw new Exception("File Copy Failed", ex);
            }
        }
        
        public Tuple<string,string> GetFileName(IFormFile file)
        {
            int splitCount = file.FileName.Split(".").Count();
            string fileExtension = file.FileName.Split('.')[splitCount - 1];
            string fileName = Guid.NewGuid().ToString() + "." + fileExtension;
            return new Tuple<string, string>(fileName, fileExtension);
        }
        
        public void DeleteFiles(Image[] images)
        {
            try
            {
                string path = Path.GetFullPath(Path.Combine(Environment.CurrentDirectory, "ImagesVehicle"));
                foreach (var image in images)
                {
                    string route = Path.Combine(path, image.Name);
                    File.Delete(route);
                    if (File.Exists(route))
                    {
                        _logger.LogInformation($"La imagen con el Id {image.Id} del vehiculo con Id {image.VehicleId}, no pudo ser eliminada del directorio.");
                    }
                    else
                    {
                        _logger.LogInformation($"La imagen con el Id {image.Id} del vehiculo con Id {image.VehicleId}, ha sido eliminada del directorio exitosamente.");
                    }
                }
            }
            catch (Exception e)
            {
                _logger.LogInformation($"Las imagenes del vehiculo con Id {images[0].VehicleId}, no pudieron ser eliminadas del directorio. Error: " + e.Message);
            }
        }
    }
}
