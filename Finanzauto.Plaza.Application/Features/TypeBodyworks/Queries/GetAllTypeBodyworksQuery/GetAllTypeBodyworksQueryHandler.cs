
using AutoMapper;
using Finanzauto.Plaza.Application.Contracts.Persistence;
using Finanzauto.Plaza.Application.Exceptions;
using Finanzauto.Plaza.Application.Features.Shared.VMs;
using Finanzauto.Plaza.Application.Specifications.Vehicles;
using Finanzauto.Plaza.Domain;
using MediatR;

namespace Finanzauto.Plaza.Application.Features.TypeBodyworks.Queries.GetAllTypeBodyworksQuery
{
    public class GetAllTypeBodyworksQueryHandler : IRequestHandler<GetAllTypeBodyworksQuery, List<TypeBodyworkVM>>
    {
        private readonly IUnitOfWork _unitOfWork;
        private readonly IMapper _mapper;

        public GetAllTypeBodyworksQueryHandler(IUnitOfWork unitOfWork, IMapper mapper)
        {
            _unitOfWork = unitOfWork;
            _mapper = mapper;
        }

        public async Task<List<TypeBodyworkVM>> Handle(GetAllTypeBodyworksQuery request, CancellationToken cancellationToken)
        {

            if (!request.StatusVehicleId.HasValue)
            {
                var typeBodyworks = await _unitOfWork.Repository<TypeBodywork>().GetAllAsync();
                if (!typeBodyworks.Any()) throw new NotFoundException("No hay tipos de carrocerías registradas");
                var typeBodyworkVMs = _mapper.Map<List<TypeBodyworkVM>>(typeBodyworks);

                return typeBodyworkVMs;
            }
            else
            {
                var vehicleParameters = new VehiclesWithRelatedDataSpecificationParams() { StatusVehicleId = request.StatusVehicleId };
                var spec = new VehiclesWithRelatedDataSpecification(vehicleParameters);
                var vehicles = _unitOfWork.Repository<Vehicle>().GetAllWithSpec(spec).Result.DistinctBy(x => x.TypeBodyworkId).ToList();

                List<TypeBodyworkVM> typeBodyworkVMs = new List<TypeBodyworkVM>();
                foreach (var item in vehicles)
                {
                    var typeBodyworks = await _unitOfWork.Repository<TypeBodywork>().GetByIdAsync(item.TypeBodyworkId);
                    typeBodyworkVMs.Add(_mapper.Map<TypeBodyworkVM>(typeBodyworks));

                }

                return typeBodyworkVMs;

            }
        }
    }
}
