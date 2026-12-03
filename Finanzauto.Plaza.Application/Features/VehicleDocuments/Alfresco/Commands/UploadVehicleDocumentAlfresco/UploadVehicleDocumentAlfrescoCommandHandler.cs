using Finanzauto.Plaza.Application.Contracts.Persistence;
using Finanzauto.Plaza.Application.Exceptions;
using Finanzauto.Plaza.Application.Features.Shared.VMs;
using Finanzauto.Plaza.Domain;
using Finanzauto.Plaza.Domain.Alfresco;

using MediatR;

namespace Finanzauto.Plaza.Application.Features.VehicleDocuments.Alfresco.Commands.UploadVehicleDocumentAlfresco
{
    public class UploadVehicleDocumentAlfrescoCommandHandler : IRequestHandler<UploadVehicleDocumentAlfrescoCommand, VehicleDocumentVm>
    {
        private readonly IUnitOfWork _unitOfWork;
        private readonly IAlfrescoService _alfrescoService;

        public UploadVehicleDocumentAlfrescoCommandHandler(IUnitOfWork unitOfWork, IAlfrescoService alfrescoService)
        {
            _unitOfWork = unitOfWork;
            _alfrescoService = alfrescoService;
        }

        public async Task<VehicleDocumentVm> Handle(UploadVehicleDocumentAlfrescoCommand request, CancellationToken cancellationToken)
        {
            if (request.File is null || request.File.Length == 0)
                throw new BadRequestException("Debe adjuntar un archivo válido");

            var vehicle = await _unitOfWork.Repository<Vehicle>().GetByIdAsync(request.VehicleId);

            if (vehicle is null)
                throw new NotFoundException($"No se encontró el vehiculo con el id {request.VehicleId}");

            var extension = Path.GetExtension(request.File.FileName);
            var fileName = $"{Guid.NewGuid():N}{extension}";
            var relativePath = $"vehicles/{vehicle.VehicleId}/documents";

            await using var stream = request.File.OpenReadStream();
            var uploadResult = await _alfrescoService.UploadFileAsync(stream, fileName, request.File.FileName, request.File.ContentType, relativePath: relativePath);

            if (uploadResult.IsFailure || uploadResult.Value is null)
                throw new BadRequestException("No fue posible subir el documento al gestor documental.");

            var document = await _unitOfWork.Repository<VehicleDocument>().AddAsync(new VehicleDocument
            {
                VehicleId = vehicle.VehicleId,
                ObjectKey = $"{relativePath}/{fileName}",
                FileName = fileName,
                OriginalName = request.File.FileName,
                ContentType = request.File.ContentType,
                Size = request.File.Length,
                Concept = request.Concept,
                NodeId = uploadResult.Value.Entry.Id
            });

            return new VehicleDocumentVm
            {
                Id = document.Id,
                VehicleId = document.VehicleId,
                ObjectKey = document.ObjectKey,
                FileName = document.FileName,
                OriginalName = document.OriginalName,
                ContentType = document.ContentType,
                Size = document.Size,
                Concept = document.Concept,
                NodeId = document.NodeId,
                CreatedDate = document.CreatedDate
            };
        }
    }
}
