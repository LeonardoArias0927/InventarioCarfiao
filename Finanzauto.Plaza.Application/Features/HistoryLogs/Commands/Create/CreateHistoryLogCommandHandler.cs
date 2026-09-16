using Finanzauto.Plaza.Application.Contracts.Persistence;
using Finanzauto.Plaza.Application.Contracts.Services;
using Finanzauto.Plaza.Domain;

using MediatR;

namespace Finanzauto.Plaza.Application.Features.HistoryLogs.Commands.Create
{
    public class CreateHistoryLogCommandHandler : IRequestHandler<CreateHistoryLogCommand>
    {
        private readonly IUnitOfWork _unitOfWork;
        private readonly ICurrentUserService _currentUserService;

        public CreateHistoryLogCommandHandler(IUnitOfWork unitOfWork, ICurrentUserService currentUserService)
        {
            _unitOfWork = unitOfWork;
            _currentUserService = currentUserService;
        }

        public async Task<Unit> Handle(CreateHistoryLogCommand request, CancellationToken cancellationToken)
        {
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

            return Unit.Value;
        }
    }
}
