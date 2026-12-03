using Finanzauto.Plaza.Application.Contracts.Persistence;
using Finanzauto.Plaza.Application.Contracts.Services;
using Finanzauto.Plaza.Application.Exceptions;
using Finanzauto.Plaza.Domain;

using MediatR;

namespace Finanzauto.Plaza.Application.Features.VehicleDocuments.Queries.GetVehicleDocumentFile
{
    public class GetVehicleDocumentFileQueryHandler : IRequestHandler<GetVehicleDocumentFileQuery, (Stream file, string mimeType, string fileName)>
    {
        private readonly IUnitOfWork _unitOfWork;
        private readonly IMinioService _minioService;

        public GetVehicleDocumentFileQueryHandler(IUnitOfWork unitOfWork, IMinioService minioService)
        {
            _unitOfWork = unitOfWork;
            _minioService = minioService;
        }

        public async Task<(Stream file, string mimeType, string fileName)> Handle(GetVehicleDocumentFileQuery request, CancellationToken cancellationToken)
        {
            var document = await _unitOfWork.Repository<VehicleDocument>().GetByIdAsync(request.Id);

            if (document is null || document.NodeId is not null)
                throw new NotFoundException("Documento no encontrado");

            var (file, contentType) = await _minioService.DownloadFileAsync(document.ObjectKey, cancellationToken);

            return (file, contentType, document.OriginalName ?? document.FileName);
        }
    }
}
