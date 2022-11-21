using AutoMapper;
using Finanzauto.Plaza.Application.Contracts.Persistence;
using Finanzauto.Plaza.Application.Exceptions;
using Finanzauto.Plaza.Application.Features.Shared.VMs;
using Finanzauto.Plaza.Application.Features.Vehicles.Queries.GetVehicleById;
using Finanzauto.Plaza.Application.Specifications.Colserautos;
using Finanzauto.Plaza.Application.Specifications.Images;
using Finanzauto.Plaza.Application.Specifications.Vehicles;
using Finanzauto.Plaza.Domain;
using MediatR;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Finanzauto.Plaza.Application.Features.Colserautos.Queries.GetColserautosByVehicleId
{
    public class GetColserautosByVehicleIdQueryHandler : IRequestHandler<GetColserautosByVehicleIdQuery, List<ColserautoVehicleVM>>
    {
        private readonly IUnitOfWork _unitOfWork;
        private readonly IMapper _mapper;

        public GetColserautosByVehicleIdQueryHandler(IUnitOfWork unitOfWork, IMapper mapper)
        {
            _unitOfWork = unitOfWork;
            _mapper = mapper;
        }

        public async Task<List<ColserautoVehicleVM>> Handle(GetColserautosByVehicleIdQuery request, CancellationToken cancellationToken)
        {
            var spec = new ColserautoByVehicleIdSpecification(request.VehicleId);
            var colserauto = await _unitOfWork.Repository<ColserautoVehicle>().GetAllWithSpec(spec);
            if (!colserauto.Any()) throw new NotFoundException($"No hay registros de colserauto para el vehiculo con Id {request.VehicleId}");
            return _mapper.Map<List<ColserautoVehicleVM>>(colserauto);
            
        }
    }
}
