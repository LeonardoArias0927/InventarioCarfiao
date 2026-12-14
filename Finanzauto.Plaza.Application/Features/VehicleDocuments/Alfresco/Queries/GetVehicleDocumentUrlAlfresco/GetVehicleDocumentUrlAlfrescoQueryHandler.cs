using Finanzauto.Plaza.Application.Contracts.Persistence;
using Finanzauto.Plaza.Application.Exceptions;
using Finanzauto.Plaza.Domain;
using Finanzauto.Plaza.Domain.Alfresco;

using MediatR;

namespace Finanzauto.Plaza.Application.Features.VehicleDocuments.Alfresco.Queries.GetVehicleDocumentUrlAlfresco
{
    /// <summary>
    /// Equivalente a la URL prefirmada de MinIO: crea un enlace compartido de Alfresco que vence en <c>ExpiryInSeconds</c>.
    /// </summary>
    public class GetVehicleDocumentUrlAlfrescoQueryHandler : IRequestHandler<GetVehicleDocumentUrlAlfrescoQuery, string>
    {
        private readonly IUnitOfWork _unitOfWork;
        private readonly IAlfrescoService _alfrescoService;

        public GetVehicleDocumentUrlAlfrescoQueryHandler(IUnitOfWork unitOfWork, IAlfrescoService alfrescoService)
        {
            _unitOfWork = unitOfWork;
            _alfrescoService = alfrescoService;
        }

        public async Task<string> Handle(GetVehicleDocumentUrlAlfrescoQuery request, CancellationToken cancellationToken)
        {
            var document = await _unitOfWork.Repository<VehicleDocument>().GetByIdAsync(request.Id);

            if (document?.NodeId is null)
                throw new NotFoundException("Documento no encontrado");

            var result = await _alfrescoService.GetSharedLinkUrlAsync(document.NodeId.Value, DateTimeOffset.UtcNow.AddSeconds(request.ExpiryInSeconds));

            if (result.IsFailure || string.IsNullOrEmpty(result.Value))
                throw new BadRequestException("No fue posible generar el enlace del documento en el gestor documental.");

            return result.Value;
        }
    }
}
