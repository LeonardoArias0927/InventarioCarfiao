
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
using System.Drawing;
using Image = Finanzauto.Plaza.Domain.Image;
using Img = System.Drawing.Image;

namespace Finanzauto.Plaza.Application.Features.Images.Commands.UploadImages
{
    public class UploadImagesCommandHandler : IRequestHandler<UploadImagesCommand, ImageVehicleVM>
    {
        private readonly IUnitOfWork _unitOfWork;
        private readonly ILogger<UpdateVehicleCommandHandler> _logger;
        private readonly IMediator _mediator;
        private readonly string[] supportedTypes;
        private readonly int maxLength;
        private readonly string[] resolutionImg;
        public UploadImagesCommandHandler(IUnitOfWork unitOfWork, ILogger<UpdateVehicleCommandHandler> logger, IMediator mediator)
        {
            _unitOfWork = unitOfWork;
            _logger = logger;
            _mediator = mediator;
            supportedTypes = _mediator.Send(new GetConfigurationByKeyQuery("ExtensionsImageVehicle")).Result.Value.ToLower().Split(",");
            maxLength = Int32.Parse(_mediator.Send(new GetConfigurationByKeyQuery("SizeImageVehicle")).Result.Value);
            resolutionImg = _mediator.Send(new GetConfigurationByKeyQuery("ResolucionImagenVehiculo")).Result.Value.ToLower().Split(","); 
        }

        public async Task<ImageVehicleVM> Handle(UploadImagesCommand request, CancellationToken cancellationToken)
        {
            if (request.Files.Count == 0)
                throw new NotFoundException("No se encontraron imagenes para cargar");

            var vehicleExists = await _unitOfWork.Repository<Vehicle>().GetByIdAsync(request.VehicleId);
            if (vehicleExists == null)
                throw new NotFoundException("No se encontró el vehiculo con ese id");

            var spec = new ImagesByVehicleIdSpecification(request.VehicleId);
            var imgsToRemove = await _unitOfWork.Repository<Image>().GetAllWithSpec(spec);

            var isDeleted = DeleteFiles(imgsToRemove.ToArray());
            if (!isDeleted)
                DeleteFiles(imgsToRemove.ToArray());

            _unitOfWork.Repository<Image>().DeleteRangeAsync(imgsToRemove.ToArray());

            _logger.LogInformation($"Las ({imgsToRemove.Count}) imagenes del vehiculo {request.VehicleId} han sido eliminadas para actualización.");

            List<Image> savedFiles = await SaveFile(request.Files);
            
            var route = _mediator.Send(new GetConfigurationByKeyQuery("RouteImageVehicle")).Result.Value;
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
                        var validationFile = ValidateUpload(file, fileName);
                        if (validationFile.Item1)
                        {
                            string route = Path.GetFullPath(path + $"\\{fileName.Item1}");
                            using (var stream = new FileStream(route, FileMode.Create))
                            {
                                await file.CopyToAsync(stream);
                                stream.Dispose();
                            }
                        }
                        else
                            throw new BadRequestException("Error: " + validationFile.Item2);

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
                throw new BadRequestException("File Copy Failed - " + ex.Message);
            }
        }

        private Tuple<bool, string> ValidateUpload(IFormFile file, Tuple<string, string> fileName)
        {
            try
            {

                using (var image = Img.FromStream(file.OpenReadStream()))
                {
                    if (image.Width < Int32.Parse(resolutionImg[0]))
                        return new Tuple<bool, string>(false, $"La resolución de la imagen debe ser superior a {resolutionImg[0]}x{resolutionImg[1]}. Resolución actual {image.Width}x{image.Height} " );

                    if (image.Height < Int32.Parse(resolutionImg[1]))
                        return new Tuple<bool, string>(false, $"La resolución de la imagen debe ser superior a {resolutionImg[0]}x{resolutionImg[1]}. Resolución actual {image.Width}x{image.Height} ");
                }

                if (!supportedTypes.Contains(fileName.Item2.ToLower()))
                    return new Tuple<bool, string>(false, $"Tipo de archivo ({fileName.Item2.ToLower()}) no valido.");

                if (!supportedTypes.Contains(file.ContentType.Split("/")[1]))
                    return new Tuple<bool, string>(false, $"Tipo de archivo ({file.ContentType}) no valido.");

                if (file.Length > maxLength)
                    return new Tuple<bool, string>(false, "El archivo supera el tamaño permitido.");

                return new Tuple<bool, string>(true, "OK");
            }
            catch
            {
                return new Tuple<bool, string>(false, "ha ocurrido un error al intententar validar el archivo");
            }
        }

        private Tuple<string,string> GetFileName(IFormFile file)
        {
            int splitCount = file.FileName.Split(".").Count();
            string fileExtension = file.FileName.Split('.')[splitCount - 1];
            string fileName = Guid.NewGuid().ToString() + "." + fileExtension;
            return new Tuple<string, string>(fileName, fileExtension);
        }
        
        private bool DeleteFiles(Image[] images)
        {
            try
            {
                foreach (var image in images)
                {
                    string path = Path.GetFullPath(Path.Combine(Environment.CurrentDirectory, "ImagesVehicle"));
                    string route = Path.Combine(path, image.Name);
                    if (File.Exists(route))
                        using (var stream = File.Open(route, FileMode.Open, FileAccess.Write, FileShare.ReadWrite))
                        {
                            stream.Dispose();
                            stream.Flush();
                            if (File.Exists(route))
                                File.Delete(route);

                            _logger.LogInformation($"La imagen con el Id {image.Id} del vehiculo con Id {image.VehicleId}, ha sido eliminada del directorio exitosamente.");
                        }
                }
                return true;
            }
            catch
            {
                _logger.LogInformation($"Las imagenes del vehiculo con Id {images[0].VehicleId}, no pudieron ser eliminadas del directorio.");
                return false;
            }
        }

        
    }
}
