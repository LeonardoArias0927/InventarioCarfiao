using Finanzauto.Plaza.Application.Contracts.Persistence;
using Finanzauto.Plaza.Application.Contracts.Services;
using Finanzauto.Plaza.Application.Exceptions;
using Finanzauto.Plaza.Domain;

using MediatR;

using Microsoft.Extensions.Logging;

namespace Finanzauto.Plaza.Application.Features.VehicleDocuments.Commands.DeleteVehicleDocument
{
    public class DeleteVehicleDocumentCommandHandler : IRequestHandler<DeleteVehicleDocumentCommand>
    {
        private readonly IUnitOfWork _unitOfWork;
        private readonly IMinioService _minioService;
        private readonly ILogger<DeleteVehicleDocumentCommandHandler> _logger;

        public DeleteVehicleDocumentCommandHandler(IUnitOfWork unitOfWork, IMinioService minioService, ILogger<DeleteVehicleDocumentCommandHandler> logger)
        {
            _unitOfWork = unitOfWork;
            _minioService = minioService;
            _logger = logger;
        }

        public async Task<Unit> Handle(DeleteVehicleDocumentCommand request, CancellationToken cancellationToken)
        {
            var document = await _unitOfWork.Repository<VehicleDocument>().GetByIdAsync(request.Id);

            if (document is null || document.NodeId is not null)
                throw new NotFoundException("Documento no encontrado");

            await _unitOfWork.Repository<VehicleDocument>().DeleteAsync(document);

            try
            {
                await _minioService.DeleteFileAsync(document.ObjectKey, cancellationToken);
            }
            catch (Exception ex)
            {
                // El registro ya se eliminó; si MinIO falla solo queda el objeto huérfano.
                _logger.LogError(ex, "No fue posible eliminar el objeto {ObjectKey} de MinIO", document.ObjectKey);
            }

            return Unit.Value;
        }
    }
}
