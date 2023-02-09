using AutoMapper;
using Finanzauto.Plaza.Application.Contracts.Persistence;
using Finanzauto.Plaza.Application.Features.TypeEstimates.Command.UpdateTypeEstimate;
using Finanzauto.Plaza.Application.Features.TypeEstimates.Command.CreateTypeEstimate;
using Finanzauto.Plaza.Application.Features.TypeEstimates.Command.CreateTypeEstimate;
using Finanzauto.Plaza.Application.Features.Vehicles.Commands.CreateVehicle;
using Finanzauto.Plaza.Domain;
using MediatR;
using Microsoft.Extensions.Logging;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Finanzauto.Plaza.Application.Features.TypeEstimates.Command.UpdateTypeEstimate
{
    public class UpdateTypeEstimateCommandHandler : IRequestHandler<UpdateTypeEstimateCommand, string>
    {
        private readonly IUnitOfWork _unitOfWork;
        private readonly IMapper _mapper;
        private readonly ILogger<CreateVehicleCommandHandler> _logger;
        private readonly IMediator _mediator;
        public UpdateTypeEstimateCommandHandler(IUnitOfWork unitOfWork, IMapper mapper, ILogger<CreateVehicleCommandHandler> logger, IMediator mediator)
        {
            _unitOfWork = unitOfWork;
            _mapper = mapper;
            _logger = logger;
            _mediator = mediator;
        }

        public async Task<string> Handle(UpdateTypeEstimateCommand request, CancellationToken cancellationToken)
        {
            var TypeEstimateToUpdate = await _unitOfWork.Repository<TypeEstimate>().GetByIdAsync(request.Id);
            _mapper.Map(request, TypeEstimateToUpdate, typeof(UpdateTypeEstimateCommand), typeof(TypeEstimate));

            await _unitOfWork.Repository<TypeEstimate>().UpdateAsync(TypeEstimateToUpdate);

            return "Actualización exitosa";
        }
    }
}
