using AutoMapper;
using Finanzauto.Plaza.Application.Contracts.Persistence;
using Finanzauto.Plaza.Application.Features.Colserautos.Command.UpdateColserauto;
using Finanzauto.Plaza.Application.Features.Vehicles.Commands.CreateVehicle;
using Finanzauto.Plaza.Domain;
using MediatR;
using Microsoft.Extensions.Logging;

namespace Finanzauto.Plaza.Application.Features.Colserautos.Command.UpdateColserautoVehicle
{
    public class UpdateColserautoVehicleCommandHandler : IRequestHandler<UpdateColserautoVehicleCommand, string>
    {
        private readonly IUnitOfWork _unitOfWork;
        private readonly IMapper _mapper;
        public UpdateColserautoVehicleCommandHandler(IUnitOfWork unitOfWork, IMapper mapper)
        {
            _unitOfWork = unitOfWork;
            _mapper = mapper;
        }

        public async Task<string> Handle(UpdateColserautoVehicleCommand request, CancellationToken cancellationToken)
        {
            List<ColserautoVehicle> colserautosToUpdate = new List<ColserautoVehicle>();
            foreach (var item in request.colserautoVehicles)
            {
                var colserautoVehiclesToUpdate = _unitOfWork.Repository<ColserautoVehicle>().GetAllAsync().Result.FirstOrDefault(x => x.VehicleId == item.VehicleId && x.ColserautoId == item.ColserautoId);
                _mapper.Map(item, colserautoVehiclesToUpdate, typeof(UpdateColserautoCommand), typeof(ColserautoVehicle));
                colserautosToUpdate.Add(colserautoVehiclesToUpdate);
            }

            await _unitOfWork.Repository<ColserautoVehicle>().UpdateRangeAsync(colserautosToUpdate);

            return "Actualización exitosa";
        }
    }
}
