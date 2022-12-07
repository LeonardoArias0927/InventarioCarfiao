using AutoMapper;
using Finanzauto.Plaza.Application.Contracts.Persistence;
using Finanzauto.Plaza.Application.Features.Colserautos.Command.UpdateColserauto;
using Finanzauto.Plaza.Application.Features.Vehicles.Commands.UpdateVehicle;
using Finanzauto.Plaza.Application.Features.Vehicles.Commands.UpdateVehicleStatus;
using Finanzauto.Plaza.Domain;
using MediatR;

namespace Finanzauto.Plaza.Application.Features.Requests.Command.UpdateRequest
{
    public class UpdateRequestCommandHandler : IRequestHandler<UpdateRequestCommand, string>
    {
        private readonly IUnitOfWork _unitOfWork;
        private readonly IMapper _mapper;
        private readonly IMediator _mediator;
        public UpdateRequestCommandHandler(IUnitOfWork unitOfWork, IMapper mapper, IMediator mediator)
        {
            _unitOfWork = unitOfWork;
            _mapper = mapper;
            _mediator = mediator;
        }

        public async Task<string> Handle(UpdateRequestCommand request, CancellationToken cancellationToken)
        {
            var requestToUpdate = await _unitOfWork.Repository<Request>().GetByIdAsync(request.Id);
            _mapper.Map(request, requestToUpdate, typeof(UpdateRequestCommand), typeof(Request));
            await _unitOfWork.Repository<Request>().UpdateAsync(requestToUpdate);

            foreach (var item in request.DetailRequests)
            {
                DetailRequest detail =  new DetailRequest();
                var detailToUpdate = await _unitOfWork.Repository<DetailRequest>().GetByIdAsync(item.Id);
                // LR | 06/12/2022 | si existe actualiza, si no, crea un nuevo registro
                if (detailToUpdate == null)
                    detail = await _unitOfWork.Repository<DetailRequest>().AddAsync(_mapper.Map<DetailRequest>(item));
                else
                {
                    _mapper.Map(item, detailToUpdate, typeof(UpdateRequestCommand), typeof(DetailRequest));
                    detail = await _unitOfWork.Repository<DetailRequest>().UpdateAsync(detailToUpdate);
                }

                item.Observations.ForEach(x => x.DetailRequestId = detail.Id);
                // LR | 07/12/2022 | si existe actualiza, si no, crea un nuevo registro
                foreach (var observation in item.Observations)
                {
                    var observationToUpdate = await _unitOfWork.Repository<Observation>().GetByIdAsync(observation.Id);
                    if (observationToUpdate == null)
                        await _unitOfWork.Repository<Observation>().AddAsync(_mapper.Map<Observation>(observation));
                    else
                    {
                        _mapper.Map(observation, observationToUpdate, typeof(UpdateRequestCommand), typeof(Observation));
                        await _unitOfWork.Repository<Observation>().UpdateAsync(observationToUpdate);
                    }
                }
            }

            UpdateVehicleStatusCommand _command = new UpdateVehicleStatusCommand()
            {
                VehicleId = requestToUpdate.VehicleId,
                StatusVehicleId = requestToUpdate.StatusVehicleId
            };
            await _mediator.Send(_command);

            return "Actualización exitosa";
        }
    }
}
