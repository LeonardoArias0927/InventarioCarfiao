using Finanzauto.Plaza.Application.Contracts.Persistence;
using Finanzauto.Plaza.Application.Contracts.Services;
using Finanzauto.Plaza.Application.Exceptions;
using Finanzauto.Plaza.Domain;

using MediatR;

namespace Finanzauto.Plaza.Application.Features.HistoryLogs.Commands.Create
{
    public class CreateHistoryLogCommandHandler : IRequestHandler<CreateHistoryLogCommand>
    {
        private readonly IUnitOfWork _unitOfWork;
        private readonly ICurrentUserService _currentUserService;
        private readonly IDashboardNotifier _dashboardNotifier;

        public CreateHistoryLogCommandHandler(IUnitOfWork unitOfWork, ICurrentUserService currentUserService, IDashboardNotifier dashboardNotifier)
        {
            _unitOfWork = unitOfWork;
            _currentUserService = currentUserService;
            _dashboardNotifier = dashboardNotifier;
        }

        public async Task<Unit> Handle(CreateHistoryLogCommand request, CancellationToken cancellationToken)
        {
            var validator = new CreateHistoryLogCommandValidator();

            var result = validator.Validate(request);

            if (!result.IsValid)
                throw new BadRequestException($"Existen errores de validación: {string.Join(", ", result.Errors?.Select(_ => _.ErrorMessage))}");

            Guid? vehicleId = null;

            if (!string.IsNullOrEmpty(request.LicensePlate))
            {
                var vehicle = await _unitOfWork.Repository<Vehicle>().GetAsync(_ => _.LicencePlate == request.LicensePlate);

                vehicleId = vehicle?.FirstOrDefault()?.VehicleId;
            }

            await _unitOfWork.Repository<HistoryLog>().AddAsync(new HistoryLog()
            {
                Date = request.Date,
                OrderNumber = request.OrderNumber,
                Value = request.Value,
                Description = request.Description,
                Supplier = request.Supplier,
                UserId = _currentUserService.GetCurrentUserId(),
                LicensePlate = request.LicensePlate,
                VehicleId = vehicleId
            });

            await _dashboardNotifier.NotifyDashboardUpdated(cancellationToken);

            return Unit.Value;
        }
    }
}
