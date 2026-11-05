using Finanzauto.Plaza.Application.Contracts.Persistence;
using Finanzauto.Plaza.Application.Exceptions;
using Finanzauto.Plaza.Application.Extensions;
using Finanzauto.Plaza.Application.Features.Shared.Queries;
using Finanzauto.Plaza.Application.Features.Shared.VMs;
using Finanzauto.Plaza.Domain;

using MediatR;

using Microsoft.EntityFrameworkCore;

namespace Finanzauto.Plaza.Application.Features.HistoryLogs.Querys.HistoryLogsPaginated
{
    public class GetHistoryLogsByVehicleQueryHandler : IRequestHandler<GetHistoryLogsByVehicleQuery, PaginationVM<HistoryLogVm>>
    {
        private readonly IUnitOfWork _unitOfWork;

        public GetHistoryLogsByVehicleQueryHandler(IUnitOfWork unitOfWork)
        {
            _unitOfWork = unitOfWork;
        }

        public async Task<PaginationVM<HistoryLogVm>> Handle(GetHistoryLogsByVehicleQuery request, CancellationToken cancellationToken)
        {
            if (request.VehicleId is null && string.IsNullOrEmpty(request.LicensePlate))
                throw new BadRequestException("Debe indicar el vehículo o la placa para consultar el histórico");

            var query = _unitOfWork.Set<HistoryLog>()
                .AsNoTracking();

            if (request.VehicleId is not null)
                query = query.Where(_ => _.VehicleId == request.VehicleId);

            if (!string.IsNullOrEmpty(request.LicensePlate))
                query = query.Where(_ => _.Vehicle!.LicencePlate == request.LicensePlate);

            var finalQuery = query.OrderByDescending(_ => _.CreatedDate).Select(_ => new HistoryLogVm()
            {
                Date = _.Date,
                Description = _.Description,
                LicensePlate = _.Vehicle!.LicencePlate,
                OrderNumber = _.OrderNumber,
                Supplier = _.Supplier,
                Value = _.Value,
                VehicleId = _.VehicleId
            });

            return await finalQuery.ToPaginatedCollection(request.PageIndex, request.PageSize, cancellationToken);
        }
    }
}
