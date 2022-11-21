using AutoMapper;
using Finanzauto.Plaza.Application.Contracts.Persistence;
using Finanzauto.Plaza.Application.Exceptions;
using Finanzauto.Plaza.Application.Features.Configurations.Queries.GetConfigurationByKey;
using Finanzauto.Plaza.Application.Features.Shared.VMs;
using Finanzauto.Plaza.Application.Features.Vehicles.Commands.UpdateVehicle;
using Finanzauto.Plaza.Domain;
using MediatR;
using Microsoft.Extensions.Logging;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Finanzauto.Plaza.Application.Features.VehicleFeatures.Common.UpdateVehicleFeature
{
    public class UpdateVehicleFeatureCommandHandler : IRequestHandler<UpdateVehicleFeatureCommand, int>
    {
        private readonly IUnitOfWork _unitOfWork;
        private readonly IMapper _mapper;
        private readonly ILogger<UpdateVehicleCommandHandler> _logger;

        public UpdateVehicleFeatureCommandHandler(IUnitOfWork unitOfWork, IMapper mapper, ILogger<UpdateVehicleCommandHandler> logger)
        {
            _unitOfWork = unitOfWork;
            _mapper = mapper;
            _logger = logger;
        }

        public async Task<int> Handle(UpdateVehicleFeatureCommand request, CancellationToken cancellationToken)
        {
            var featureToUpdate = await _unitOfWork.Repository<Feature>().GetByIdAsync(request.Id);

            if (featureToUpdate == null)
            {
                _logger.LogError($"No se encontró la caracteristica con id {request.Id}");
                throw new NotFoundException($"No se encontró la caracteristica con id {request.Id}");
            }

            _mapper.Map(request, featureToUpdate, typeof(UpdateVehicleFeatureCommand), typeof(Feature));

            await _unitOfWork.Repository<Feature>().UpdateAsync(featureToUpdate);

            _logger.LogInformation($"Se actualizó la caracteristica con id {request.Id}");

            return featureToUpdate.Id;

        }
    }
}
