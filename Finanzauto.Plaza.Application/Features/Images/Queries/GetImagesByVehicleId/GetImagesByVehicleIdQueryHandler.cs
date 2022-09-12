using AutoMapper;
using Finanzauto.Plaza.Application.Contracts.Persistence;
using Finanzauto.Plaza.Application.Exceptions;
using Finanzauto.Plaza.Application.Features.Shared.VMs;
using Finanzauto.Plaza.Application.Features.Vehicles.Queries.GetVehicleById;
using Finanzauto.Plaza.Application.Specifications.Images;
using Finanzauto.Plaza.Application.Specifications.Vehicles;
using Finanzauto.Plaza.Domain;
using MediatR;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Finanzauto.Plaza.Application.Features.Images.Queries.GetImagesByVehicleId
{
    public class GetImagesByVehicleIdQueryHandler : IRequestHandler<GetImagesByVehicleIdQuery, List<ImageVM>>
    {
        private readonly IUnitOfWork _unitOfWork;
        private readonly IMapper _mapper;

        public GetImagesByVehicleIdQueryHandler(IUnitOfWork unitOfWork, IMapper mapper)
        {
            _unitOfWork = unitOfWork;
            _mapper = mapper;
        }

        public async Task<List<ImageVM>> Handle(GetImagesByVehicleIdQuery request, CancellationToken cancellationToken)
        {
            var spec = new ImagesByVehicleIdSpecification(request.VehicleId);
            var imagesVehicle = await _unitOfWork.Repository<Image>().GetAllWithSpec(spec);
            if (!imagesVehicle.Any()) throw new NotFoundException($"No hay imagenes registradas para el vehiculo con Id {request.VehicleId}");
            return _mapper.Map<List<ImageVM>>(imagesVehicle);
        }
    }
}
