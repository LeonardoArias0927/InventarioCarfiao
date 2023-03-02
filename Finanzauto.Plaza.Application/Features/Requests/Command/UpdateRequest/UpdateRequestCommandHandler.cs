using AutoMapper;
using Finanzauto.Plaza.Application.Contracts.Persistence;
using Finanzauto.Plaza.Application.Features.Alerts.Commands.UploadTypeRequestAlert;
using Finanzauto.Plaza.Application.Features.Colserautos.Command.UpdateColserauto;
using Finanzauto.Plaza.Application.Features.Shared.VMs;
using Finanzauto.Plaza.Application.Features.Vehicles.Commands.UpdateVehicle;
using Finanzauto.Plaza.Application.Features.Vehicles.Commands.UpdateVehicleStatus;
using Finanzauto.Plaza.Application.Models.Identity;
using Finanzauto.Plaza.Application.Specifications.Requests;
using Finanzauto.Plaza.Domain;
using MediatR;
using System.Net;
using System.Security.Cryptography.X509Certificates;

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
            requestToUpdate.LastModifiedBy = request.UserSenderId;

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
                    observation.DetailRequestId = detail.Id;
                    var observationToUpdate = await _unitOfWork.Repository<Observation>().GetByIdAsync(observation.Id);
                    if (observationToUpdate == null)
                        await _unitOfWork.Repository<Observation>().AddAsync(_mapper.Map<Observation>(observation));
                    else
                    {
                        _mapper.Map(observation, observationToUpdate, typeof(UpdateRequestCommand), typeof(Observation));
                        await _unitOfWork.Repository<Observation>().UpdateAsync(observationToUpdate);
                    }
                }
                // LR | 08/02/2023 | si existe actualiza, si no, crea un nuevo registro
                foreach (var tax in item.Taxes)
                {
                    tax.DetailRequestId = detail.Id;
                    var taxToUpdate = await _unitOfWork.Repository<DetailRequestTax>().GetByIdAsync(tax.Id);
                    if (taxToUpdate == null)
                        await _unitOfWork.Repository<DetailRequestTax>().AddAsync(_mapper.Map<DetailRequestTax>(tax));
                    else
                    {
                        _mapper.Map(tax, taxToUpdate, typeof(UpdateRequestCommand), typeof(DetailRequestTax));
                        await _unitOfWork.Repository<DetailRequestTax>().UpdateAsync(taxToUpdate);
                    }
                }
            }

            var spec = new RequestsWithRelatedDataSpecification(new RequestsWithRelatedDataSpecificationParams() { VehicleId = request.VehicleId});
            var requestsAvaliablesVehicle = _unitOfWork.Repository<Request>().GetAllWithSpec(spec).Result.Count(x => x.StatusRequestId != 14); //Completado

            string contraryUser = request.UserSenderId == requestToUpdate.ProviderId ? requestToUpdate.CreatedBy : requestToUpdate.ProviderId;

            // Crear registro para notificar novedad a quien creo la solicitud
            UploadAlertCommand moduleAlert = new UploadAlertCommand()
            {
                UserSenderId = request.UserSenderId,
                UserAddresseeId = contraryUser,
                RequestId = requestToUpdate.Id,
                TypeRequestId = requestToUpdate.TypeRequestId, 
                IsRead = false
            };

            await _mediator.Send(moduleAlert);

            // Actualizar notificación a leido de quien actualizo la solicitud
            moduleAlert = new UploadAlertCommand()
            {
                UserSenderId = contraryUser,
                UserAddresseeId = request.UserSenderId,
                RequestId = requestToUpdate.Id,
                TypeRequestId = requestToUpdate.TypeRequestId,
                IsRead = true
            };

            await _mediator.Send(moduleAlert);

            // LR | 12/01/2023 | Si el vehiculo tiene más de una cotización no completada el vehiculo seguira en estado de reparación
            //UpdateVehicleStatusCommand _command = new UpdateVehicleStatusCommand()
            //{
            //    VehicleId = requestToUpdate.VehicleId,
            //    StatusVehicleId = requestsAvaliablesVehicle > 0 ? 8 : 2,
                
            //};
            //await _mediator.Send(_command);

            // LR | 12/01/2023 | si es activacion o desactivacion de gps se actualiza el campo bool ActiveGPS del vehiculo
            UpdateVehicleCommand _command = new UpdateVehicleCommand()
            {
                VehicleId = requestToUpdate.VehicleId,
                StatusVehicleId = requestsAvaliablesVehicle > 0 ? 8 : 2,
                ActiveGPS = request.TypeRequestId == 4 && request.StatusRequestId == 14 ? true: request.TypeRequestId == 5 && request.StatusRequestId == 14? false : null,
            };
            await _mediator.Send(_command);

            return "Actualización exitosa";
        }
    }
}
