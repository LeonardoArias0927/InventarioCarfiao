using AutoMapper;
using Finanzauto.Plaza.Application.Contracts.Persistence;
using Finanzauto.Plaza.Application.Features.Colserautos.Command.CreateColserauto;
using Finanzauto.Plaza.Application.Features.Vehicles.Commands.UpdateVehicleStatus;
using Finanzauto.Plaza.Domain;
using MediatR;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Security.Cryptography.X509Certificates;
using System.Text;
using System.Threading.Tasks;

namespace Finanzauto.Plaza.Application.Features.Requests.Command.CreateRequest
{
    public class CreateRequestCommandHandler : IRequestHandler<CreateRequestCommand, string>
    {
        private readonly IUnitOfWork _unitOfWork;
        private readonly IMapper _mapper;
        private readonly IMediator _mediator;
        public CreateRequestCommandHandler(IUnitOfWork unitOfWork, IMapper mapper, IMediator mediator)
        {
            _unitOfWork = unitOfWork;
            _mapper = mapper;
            _mediator = mediator;
        }

        public async Task<string> Handle(CreateRequestCommand request, CancellationToken cancellationToken)
        {
            var requestEntity = _mapper.Map<Request>(request);
            var newRequest = await _unitOfWork.Repository<Request>().AddAsync(requestEntity);

            request.DetailRequests.ForEach(x => x.RequestId = newRequest.Id);
            foreach (var detail in request.DetailRequests)
            {
                var newDetailsRequest = await _unitOfWork.Repository<DetailRequest>().AddAsync(_mapper.Map<DetailRequest>(detail));
                detail.Observations.ForEach(x => x.DetailRequestId = newDetailsRequest.Id);
                foreach (var observation in detail.Observations)
                {
                    var observationEntity = _mapper.Map<Observation>(observation);
                    await _unitOfWork.Repository<Observation>().AddAsync(observationEntity);
                }
            }

            UpdateVehicleStatusCommand _command = new UpdateVehicleStatusCommand()
            {
                VehicleId = request.VehicleId,
                StatusVehicleId = request.StatusVehicleId
            };
            await _mediator.Send(_command);

            return "Registro exitoso.";
        }
    }
}
