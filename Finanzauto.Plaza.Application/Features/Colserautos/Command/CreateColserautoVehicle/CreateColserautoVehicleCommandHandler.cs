using AutoMapper;
using Finanzauto.Plaza.Application.Contracts.Persistence;
using Finanzauto.Plaza.Application.Features.Colserautos.Command.CreateColserauto;
using Finanzauto.Plaza.Application.Features.Colserautos.Command.UpdateColserauto;
using Finanzauto.Plaza.Application.Features.Vehicles.Commands.CreateVehicle;
using Finanzauto.Plaza.Domain;
using MediatR;
using Microsoft.Extensions.Logging;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Finanzauto.Plaza.Application.Features.Colserautos.Command.CreateColserautoVehicle
{
    public class CreateColserautoVehicleCommandHandler : IRequestHandler<CreateColserautoVehicleCommand, string>
    {
        private readonly IUnitOfWork _unitOfWork;
        private readonly IMapper _mapper;
        private readonly ILogger<CreateVehicleCommandHandler> _logger;
        private readonly IMediator _mediator;
        public CreateColserautoVehicleCommandHandler(IUnitOfWork unitOfWork, IMapper mapper, ILogger<CreateVehicleCommandHandler> logger, IMediator mediator)
        {
            _unitOfWork = unitOfWork;
            _mapper = mapper;
            _logger = logger;
            _mediator = mediator;
        }

        public async Task<string> Handle(CreateColserautoVehicleCommand request, CancellationToken cancellationToken)
        {
            // LR | 18/11/2022 | valida primero si existe para no insertarlo
            List<ColserautoVehicle> colserautoVHEntity = new List<ColserautoVehicle>();
            foreach (var item in request.colserautoVehicles)
            {
                var colserautoVehicle = _unitOfWork.Repository<ColserautoVehicle>().GetAllAsync().Result.FirstOrDefault(x => x.VehicleId == item.VehicleId && x.ColserautoId == item.ColserautoId);
                if (colserautoVehicle == null)
                    colserautoVHEntity.Add(_mapper.Map<ColserautoVehicle>(item));
            }

            if (colserautoVHEntity.Count > 0)
                await _unitOfWork.Repository<ColserautoVehicle>().AddRangeAsync(colserautoVHEntity);

            return "registro exitoso.";
        }
    }
}
