using AutoMapper;
using Finanzauto.Plaza.Application.Contracts.Persistence;
using Finanzauto.Plaza.Application.Features.Vehicles.Commands.CreateVehicle;
using Finanzauto.Plaza.Domain;
using MediatR;
using Microsoft.Extensions.Logging;

namespace Finanzauto.Plaza.Application.Features.Colserautos.Command.UpdateColserauto
{
    public class UpdateColserautoCommandHandler : IRequestHandler<UpdateColserautoCommand, string>
    {
        private readonly IUnitOfWork _unitOfWork;
        private readonly IMapper _mapper;
        private readonly ILogger<CreateVehicleCommandHandler> _logger;
        private readonly IMediator _mediator;
        public UpdateColserautoCommandHandler(IUnitOfWork unitOfWork, IMapper mapper, ILogger<CreateVehicleCommandHandler> logger, IMediator mediator)
        {
            _unitOfWork = unitOfWork;
            _mapper = mapper;
            _logger = logger;
            _mediator = mediator;
        }

        public async Task<string> Handle(UpdateColserautoCommand request, CancellationToken cancellationToken)
        {
            List<Colserauto> colserautosToUpdate = new List<Colserauto>();
            foreach (var item in request.colserautos)
            {
                var colserautoToUpdate = await _unitOfWork.Repository<Colserauto>().GetByIdAsync(item.Id);
                _mapper.Map(item, colserautoToUpdate, typeof(UpdateColserautoCommand), typeof(Colserauto));
                colserautosToUpdate.Add(colserautoToUpdate);
            }

            await _unitOfWork.Repository<Colserauto>().UpdateRangeAsync(colserautosToUpdate);

            return "Actualización exitosa";
        }
    }
}
