using Finanzauto.Plaza.Application.Contracts.Persistence;
using Finanzauto.Plaza.Application.Exceptions;
using Finanzauto.Plaza.Domain;
using Finanzauto.Plaza.Domain.Alfresco;

using MediatR;

namespace Finanzauto.Plaza.Application.Features.VehicleDocuments.Alfresco.Queries.GetVehicleDocumentFileAlfresco
{
    public class GetVehicleDocumentFileAlfrescoQueryHandler : IRequestHandler<GetVehicleDocumentFileAlfrescoQuery, (Stream file, string mimeType, string fileName)>
    {
        private readonly IUnitOfWork _unitOfWork;
        private readonly IAlfrescoService _alfrescoService;

        public GetVehicleDocumentFileAlfrescoQueryHandler(IUnitOfWork unitOfWork, IAlfrescoService alfrescoService)
        {
            _unitOfWork = unitOfWork;
            _alfrescoService = alfrescoService;
        }

        public async Task<(Stream file, string mimeType, string fileName)> Handle(GetVehicleDocumentFileAlfrescoQuery request, CancellationToken cancellationToken)
        {
            var document = await _unitOfWork.Repository<VehicleDocument>().GetByIdAsync(request.Id);

            if (document?.NodeId is null)
                throw new NotFoundException("Documento no encontrado");

            var result = await _alfrescoService.DownloadFileAsync(document.NodeId.Value);

            if (result.IsFailure || result.Value is null)
                throw new BadRequestException("No fue posible descargar el documento del gestor documental.");

            return (new MemoryStream(result.Value), document.ContentType ?? "application/octet-stream", document.OriginalName ?? document.FileName);
        }
    }
}
