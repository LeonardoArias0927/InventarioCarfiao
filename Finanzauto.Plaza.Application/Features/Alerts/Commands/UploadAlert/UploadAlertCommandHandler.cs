using AutoMapper;
using Finanzauto.Plaza.Application.Contracts.Persistence;
using Finanzauto.Plaza.Application.Exceptions;
using Finanzauto.Plaza.Application.Features.Colserautos.Command.UpdateColserauto;
using Finanzauto.Plaza.Application.Features.Configurations.Queries.GetConfigurationByKey;
using Finanzauto.Plaza.Application.Features.Requests.Command.UpdateRequest;
using Finanzauto.Plaza.Application.Features.Shared.VMs;
using Finanzauto.Plaza.Application.Specifications.Images;
using Finanzauto.Plaza.Domain;
using MediatR;
using Microsoft.Extensions.Logging;

namespace Finanzauto.Plaza.Application.Features.Alerts.Commands.UploadTypeRequestAlert
{
    public class UploadAlertCommandHandler : IRequestHandler<UploadAlertCommand, string>
    {
        private readonly IUnitOfWork _unitOfWork;
        private readonly IMapper _mapper;
        public UploadAlertCommandHandler(IUnitOfWork unitOfWork, IMapper mapper)
        {
            _unitOfWork = unitOfWork;
            _mapper = mapper;
        }

        public async Task<string> Handle(UploadAlertCommand request, CancellationToken cancellationToken)
        {
            var AlertToUpdate = _unitOfWork.Repository<Alert>().GetAllAsync().Result.FirstOrDefault(x => x.RequestId == request.RequestId & x.UserSenderId == request.UserSenderId);
            if (AlertToUpdate == null)
            {
                var _request = _mapper.Map<Alert>(request);
                _request.CreatedBy = request.UserSenderId;
                await _unitOfWork.Repository<Alert>().AddAsync(_request);
            }
            else
            {
                AlertToUpdate.LastModifiedBy = request.UserSenderId;
                _mapper.Map(request, AlertToUpdate, typeof(UploadAlertCommand), typeof(Alert));
                await _unitOfWork.Repository<Alert>().UpdateAsync(AlertToUpdate);
            }

            return "Actualización exitosa.";

        }
    }
}
