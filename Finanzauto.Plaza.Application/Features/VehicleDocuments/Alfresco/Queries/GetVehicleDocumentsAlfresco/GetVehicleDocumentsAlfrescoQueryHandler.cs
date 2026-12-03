using Finanzauto.Plaza.Application.Contracts.Persistence;
using Finanzauto.Plaza.Application.Features.Shared.VMs;
using Finanzauto.Plaza.Domain;

using MediatR;

using Microsoft.EntityFrameworkCore;

namespace Finanzauto.Plaza.Application.Features.VehicleDocuments.Alfresco.Queries.GetVehicleDocumentsAlfresco
{
    public class GetVehicleDocumentsAlfrescoQueryHandler : IRequestHandler<GetVehicleDocumentsAlfrescoQuery, List<VehicleDocumentVm>>
    {
        private readonly IUnitOfWork _unitOfWork;

        public GetVehicleDocumentsAlfrescoQueryHandler(IUnitOfWork unitOfWork)
        {
            _unitOfWork = unitOfWork;
        }

        public async Task<List<VehicleDocumentVm>> Handle(GetVehicleDocumentsAlfrescoQuery request, CancellationToken cancellationToken)
        {
            return await _unitOfWork.Set<VehicleDocument>()
                .AsNoTracking()
                .Where(_ => _.VehicleId == request.VehicleId && _.NodeId != null)
                .OrderByDescending(_ => _.CreatedDate)
                .Select(_ => new VehicleDocumentVm
                {
                    Id = _.Id,
                    VehicleId = _.VehicleId,
                    ObjectKey = _.ObjectKey,
                    FileName = _.FileName,
                    OriginalName = _.OriginalName,
                    ContentType = _.ContentType,
                    Size = _.Size,
                    Concept = _.Concept,
                    NodeId = _.NodeId,
                    CreatedDate = _.CreatedDate
                })
                .ToListAsync(cancellationToken);
        }
    }
}
