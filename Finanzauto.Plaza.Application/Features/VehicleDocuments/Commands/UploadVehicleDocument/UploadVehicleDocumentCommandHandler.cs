using Finanzauto.Plaza.Application.Contracts.Persistence;
using Finanzauto.Plaza.Application.Contracts.Services;
using Finanzauto.Plaza.Application.Exceptions;
using Finanzauto.Plaza.Application.Features.Shared.VMs;
using Finanzauto.Plaza.Domain;

using MediatR;

namespace Finanzauto.Plaza.Application.Features.VehicleDocuments.Commands.UploadVehicleDocument
{
    public class UploadVehicleDocumentCommandHandler : IRequestHandler<UploadVehicleDocumentCommand, VehicleDocumentVm>
    {
        private readonly IUnitOfWork _unitOfWork;
        private readonly IMinioService _minioService;

        public UploadVehicleDocumentCommandHandler(IUnitOfWork unitOfWork, IMinioService minioService)
        {
            _unitOfWork = unitOfWork;
            _minioService = minioService;
        }

        public async Task<VehicleDocumentVm> Handle(UploadVehicleDocumentCommand request, CancellationToken cancellationToken)
        {
            if (request.File is null || request.File.Length == 0)
                throw new BadRequestException("Debe adjuntar un archivo válido");

            var vehicle = await _unitOfWork.Repository<Vehicle>().GetByIdAsync(request.VehicleId);

            if (vehicle is null)
                throw new NotFoundException($"No se encontró el vehiculo con el id {request.VehicleId}");

            var extension = Path.GetExtension(request.File.FileName);
            var fileName = $"{Guid.NewGuid():N}{extension}";
            var objectKey = $"vehicles/{vehicle.VehicleId}/documents/{fileName}";

            await using var stream = request.File.OpenReadStream();
            await _minioService.UploadFileAsync(stream, objectKey, request.File.ContentType, cancellationToken);

            var document = await _unitOfWork.Repository<VehicleDocument>().AddAsync(new VehicleDocument
            {
                VehicleId = vehicle.VehicleId,
                ObjectKey = objectKey,
                FileName = fileName,
                OriginalName = request.File.FileName,
                ContentType = request.File.ContentType,
                Size = request.File.Length,
                Concept = request.Concept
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
                CreatedDate = document.CreatedDate
            };
        }
    }
}
