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
    public class GetTypeRequestAlertsByRoleQueryHandler : IRequestHandler<GetTypeRequestAlertsByRoleQuery, AlertVM>
    {
        private readonly IUnitOfWork _unitOfWork;
        private readonly IMapper _mapper;

        public GetTypeRequestAlertsByRoleQueryHandler(IUnitOfWork unitOfWork, IMapper mapper)
        {
            _unitOfWork = unitOfWork;
            _mapper = mapper;
        }

        public async Task<AlertVM> Handle(GetTypeRequestAlertsByRoleQuery request, CancellationToken cancellationToken)
        {
            var spec = new ModuleAlertsSpecification(request.RoleId);
            var moduleAlerts = await _unitOfWork.Repository<TypeRequestAlert>().GetAllWithSpec(spec);
            if (!moduleAlerts.Any()) throw new NotFoundException($"No hay alertas relacionadas a ese rol");

            var moduleAlertsVM = _mapper.Map<List<TypeRequestAlertVM>>(moduleAlerts);

            return new AlertVM()
            {
                OverallReading = moduleAlertsVM.FirstOrDefault(x => x.IsRead == false) != null? false : true,
                ModuleAlerts = moduleAlertsVM
            };

        }
    }
}
