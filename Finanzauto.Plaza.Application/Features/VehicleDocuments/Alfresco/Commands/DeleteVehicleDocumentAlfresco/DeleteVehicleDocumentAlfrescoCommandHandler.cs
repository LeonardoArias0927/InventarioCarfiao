using Finanzauto.Plaza.Application.Contracts.Persistence;
using Finanzauto.Plaza.Application.Exceptions;
using Finanzauto.Plaza.Domain;
using Finanzauto.Plaza.Domain.Alfresco;

using MediatR;

using Microsoft.Extensions.Logging;

namespace Finanzauto.Plaza.Application.Features.VehicleDocuments.Alfresco.Commands.DeleteVehicleDocumentAlfresco
{
    public class DeleteVehicleDocumentAlfrescoCommandHandler : IRequestHandler<DeleteVehicleDocumentAlfrescoCommand>
    {
        private readonly IUnitOfWork _unitOfWork;
        private readonly IAlfrescoService _alfrescoService;
        private readonly ILogger<DeleteVehicleDocumentAlfrescoCommandHandler> _logger;

        public DeleteVehicleDocumentAlfrescoCommandHandler(IUnitOfWork unitOfWork, IAlfrescoService alfrescoService, ILogger<DeleteVehicleDocumentAlfrescoCommandHandler> logger)
        {
            _unitOfWork = unitOfWork;
            _alfrescoService = alfrescoService;
            _logger = logger;
        }

        public async Task<Unit> Handle(DeleteVehicleDocumentAlfrescoCommand request, CancellationToken cancellationToken)
        {
            var document = await _unitOfWork.Repository<VehicleDocument>().GetByIdAsync(request.Id);

            if (document?.NodeId is null)
                throw new NotFoundException("Documento no encontrado");

            await _unitOfWork.Repository<VehicleDocument>().DeleteAsync(document);

            try
            {
                await _alfrescoService.DeleteNodeAsync(document.NodeId.Value);
            }
            catch (Exception ex)
            {
                // El registro ya se eliminó; si Alfresco falla solo queda el nodo huérfano.
                _logger.LogError(ex, "No fue posible eliminar el nodo {NodeId} de Alfresco", document.NodeId);
            }

            return Unit.Value;
        }
    }
}
