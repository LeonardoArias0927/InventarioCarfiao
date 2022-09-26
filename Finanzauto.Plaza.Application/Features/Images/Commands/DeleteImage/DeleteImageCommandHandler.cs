using AutoMapper;
using Finanzauto.Plaza.Application.Contracts.Persistence;
using Finanzauto.Plaza.Application.Features.Vehicles.Commands.UpdateVehicle;
using Finanzauto.Plaza.Domain;
using MediatR;
using Microsoft.Extensions.Logging;
using System.IO;

namespace Finanzauto.Plaza.Application.Features.Images.Commands.DeleteImage
{
    public class DeleteImageCommandHandler : IRequestHandler<DeleteImageCommand, string>
    {
        private readonly IUnitOfWork _unitOfWork;
        private readonly IMapper _mapper;
        private readonly ILogger<UpdateVehicleCommandHandler> _logger;

        public DeleteImageCommandHandler(IUnitOfWork unitOfWork, IMapper mapper, ILogger<UpdateVehicleCommandHandler> logger)
        {
            _unitOfWork = unitOfWork;
            _mapper = mapper;
            _logger = logger;
        }

        public async Task<string> Handle(DeleteImageCommand request, CancellationToken cancellationToken)
        {
            var imageDelete = await _unitOfWork.Repository<Image>().GetByIdAsync(request.Id);
            if (imageDelete != null) 
            {
                string path = Path.GetFullPath(Path.Combine(Environment.CurrentDirectory, "ImagesVehicle"));
                DeleteFile(Path.Combine(path, imageDelete.Name), request.Id);

                await _unitOfWork.Repository<Image>().DeleteAsync(imageDelete);
            } 

            _logger.LogInformation($"La imagen con el Id {request.Id}, ha sido eliminada exitosamente.");
            
            return $"La imagen con el Id {request.Id} ha sido eliminada exitosamente.";
        }

        public void DeleteFile(string ruta, int Id)
        {
            try
            {
                File.Delete(ruta);
                if (File.Exists(ruta))
                {
                    _logger.LogInformation($"La imagen con el Id {Id}, no pudo ser eliminada del directorio.");
                }
                else
                {
                    _logger.LogInformation($"La imagen con el Id {Id}, ha sido eliminada del directorio exitosamente.");
                }
            }
            catch (Exception ex)
            {
                _logger.LogInformation($"La imagen con el Id {Id}, no pudo ser eliminada del directorio. Error: " + ex.Message);
            }
        }
    }
} 
