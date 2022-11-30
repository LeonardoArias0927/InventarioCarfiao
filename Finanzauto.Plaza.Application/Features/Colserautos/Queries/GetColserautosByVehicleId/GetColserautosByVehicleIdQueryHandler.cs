using AutoMapper;
using Finanzauto.Plaza.Application.Contracts.Persistence;
using Finanzauto.Plaza.Application.Exceptions;
using Finanzauto.Plaza.Application.Features.Shared.VMs;
using Finanzauto.Plaza.Application.Specifications.Colserautos;
using Finanzauto.Plaza.Domain;
using MediatR;

namespace Finanzauto.Plaza.Application.Features.Colserautos.Queries.GetColserautosByVehicleId
{
    public class GetColserautosByVehicleIdQueryHandler : IRequestHandler<GetColserautosByVehicleIdQuery, List<ColserautoVehicleResponseVM>>
    {
        private readonly IUnitOfWork _unitOfWork;
        private readonly IMapper _mapper;

        public GetColserautosByVehicleIdQueryHandler(IUnitOfWork unitOfWork, IMapper mapper)
        {
            _unitOfWork = unitOfWork;
            _mapper = mapper;
        }

        public async Task<List<ColserautoVehicleResponseVM>> Handle(GetColserautosByVehicleIdQuery request, CancellationToken cancellationToken)
        {
            var spec = new ColserautoByVehicleIdSpecification(request.VehicleId);
            var colserauto = await _unitOfWork.Repository<ColserautoVehicle>().GetAllWithSpec(spec);
            if (!colserauto.Any()) throw new NotFoundException($"No hay registros de colserauto para el vehiculo con Id {request.VehicleId}");
            var colserautos = _mapper.Map<List<ColserautoVehicleResponseVM>>(colserauto);

            for (int i = 0; i < colserautos.Count; i++)
            {
                colserautos[i].Name = _unitOfWork.Repository<Colserauto>().GetByIdAsync(colserautos[i].ColserautoId).Result.Name;
            }

            return colserautos;
        }
    }
}
