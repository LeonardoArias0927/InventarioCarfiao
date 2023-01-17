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
    public class UploadTypeRequestAlertCommandHandler : IRequestHandler<UploadTypeRequestAlertCommand, string>
    {
        private readonly IUnitOfWork _unitOfWork;
        private readonly IMapper _mapper;
        public UploadTypeRequestAlertCommandHandler(IUnitOfWork unitOfWork, IMapper mapper)
        {
            _unitOfWork = unitOfWork;
            _mapper = mapper;
        }

        public async Task<string> Handle(UploadTypeRequestAlertCommand request, CancellationToken cancellationToken)
        {
            var moduleAlertToUpdate = _unitOfWork.Repository<TypeRequestAlert>().GetAllAsync().Result.FirstOrDefault(x => x.TypeRequestId == request.TypeRequestId & x.RoleId == request.RoleId);
            if (moduleAlertToUpdate == null)
            {
                await _unitOfWork.Repository<TypeRequestAlert>().AddAsync(_mapper.Map<TypeRequestAlert>(request));
            }
            else
            {
                _mapper.Map(request, moduleAlertToUpdate, typeof(UploadTypeRequestAlertCommand), typeof(TypeRequestAlert));
                await _unitOfWork.Repository<TypeRequestAlert>().UpdateAsync(moduleAlertToUpdate);
            }

            return "Actualización exitosa.";

        }
    }
}
