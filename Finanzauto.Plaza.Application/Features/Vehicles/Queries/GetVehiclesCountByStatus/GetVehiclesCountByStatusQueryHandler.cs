using Finanzauto.Plaza.Application.Contracts.Persistence;
using Finanzauto.Plaza.Application.Features.Shared.VMs;
using Finanzauto.Plaza.Domain;

using MediatR;

using Microsoft.EntityFrameworkCore;

namespace Finanzauto.Plaza.Application.Features.Vehicles.Queries.GetVehiclesCountByStatus
{
    public class GetVehiclesCountByStatusQueryHandler : IRequestHandler<GetVehiclesCountByStatusQuery, List<VehicleStatusCountVm>>
    {
        private readonly IUnitOfWork _unitOfWork;

        public GetVehiclesCountByStatusQueryHandler(IUnitOfWork unitOfWork)
        {
            _unitOfWork = unitOfWork;
        }

        public async Task<List<VehicleStatusCountVm>> Handle(GetVehiclesCountByStatusQuery request, CancellationToken cancellationToken)
        {
            return await _unitOfWork.Set<Vehicle>()
                .AsNoTracking()
                .GroupBy(_ => _.StatusVehicle!.Name)
                .Select(_ => new VehicleStatusCountVm
                {
                    State = _.Key,
                    Count = _.Count()
                })
                .ToListAsync(cancellationToken);
        }
    }
}
