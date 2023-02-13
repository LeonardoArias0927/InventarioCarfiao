using AutoMapper;
using Finanzauto.Plaza.Application.Contracts.Persistence;
using Finanzauto.Plaza.Application.Exceptions;
using Finanzauto.Plaza.Application.Features.Classes.Queries.GetAllClassesQuery;
using Finanzauto.Plaza.Application.Features.Shared.VMs;
using Finanzauto.Plaza.Application.Specifications.Colserautos;
using Finanzauto.Plaza.Application.Specifications.ModuleAlerts;
using Finanzauto.Plaza.Application.Specifications.Requests;
using Finanzauto.Plaza.Application.Specifications.Vehicles;
using Finanzauto.Plaza.Domain;
using MediatR;

namespace Finanzauto.Plaza.Application.Features.Alerts.Queries.GetModuleAlertsByRoleQuery
{
    public class GetAlertsByUserIdQueryHandler : IRequestHandler<GetAlertsByUserIdQuery, AlertVM>
    {
        private readonly IUnitOfWork _unitOfWork;
        private readonly IMapper _mapper;

        public GetAlertsByUserIdQueryHandler(IUnitOfWork unitOfWork, IMapper mapper)
        {
            _unitOfWork = unitOfWork;
            _mapper = mapper;
        }

        public async Task<AlertVM> Handle(GetAlertsByUserIdQuery request, CancellationToken cancellationToken)
        {
            var spec = new AlertsSpecification(request.UserAddresseeId);
            var moduleAlerts = await _unitOfWork.Repository<Alert>().GetAllWithSpec(spec);
            if (!moduleAlerts.Any()) return new AlertVM() { OverallReading = true};

            var moduleAlertsVM = _mapper.Map<List<ModuleAlertVM>>(moduleAlerts);

            return new AlertVM()
            {
                OverallReading = moduleAlertsVM.FirstOrDefault(x => x.IsRead == false) != null? false : true,
                ModuleAlerts = moduleAlertsVM
            };

        }
    }
}
