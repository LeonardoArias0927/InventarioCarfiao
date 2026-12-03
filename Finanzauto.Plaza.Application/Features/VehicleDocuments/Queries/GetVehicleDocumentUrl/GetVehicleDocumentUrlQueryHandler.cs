using Finanzauto.Plaza.Application.Contracts.Persistence;
using Finanzauto.Plaza.Application.Contracts.Services;
using Finanzauto.Plaza.Application.Exceptions;
using Finanzauto.Plaza.Domain;

using MediatR;

namespace Finanzauto.Plaza.Application.Features.VehicleDocuments.Queries.GetVehicleDocumentUrl
{
    public class GetVehicleDocumentUrlQueryHandler : IRequestHandler<GetVehicleDocumentUrlQuery, string>
    {
        private readonly IUnitOfWork _unitOfWork;
        private readonly IMinioService _minioService;

        public GetVehicleDocumentUrlQueryHandler(IUnitOfWork unitOfWork, IMinioService minioService)
        {
            _unitOfWork = unitOfWork;
            _minioService = minioService;
        }

        public async Task<string> Handle(GetVehicleDocumentUrlQuery request, CancellationToken cancellationToken)
        {
            var document = await _unitOfWork.Repository<VehicleDocument>().GetByIdAsync(request.Id);

            if (document is null || document.NodeId is not null)
                throw new NotFoundException("Documento no encontrado");

            return await _minioService.GetPresignedUrlAsync(document.ObjectKey, request.ExpiryInSeconds, cancellationToken);
        }
    }
}
