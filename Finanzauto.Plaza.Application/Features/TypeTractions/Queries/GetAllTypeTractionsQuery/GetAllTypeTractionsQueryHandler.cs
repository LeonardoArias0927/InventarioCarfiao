using AutoMapper;
using Finanzauto.Plaza.Application.Contracts.Persistence;
using Finanzauto.Plaza.Application.Exceptions;
using Finanzauto.Plaza.Application.Features.Shared.VMs;
using Finanzauto.Plaza.Application.Specifications.Vehicles;
using Finanzauto.Plaza.Domain;
using MediatR;

namespace Finanzauto.Plaza.Application.Features.TypeTractions.Queries.GetAllTypeTractionsQuery
{
    public class GetAllTypeTractionsQueryHandler : IRequestHandler<GetAllTypeTractionsQuery, List<TypeTractionVM>>
    {
        private readonly IUnitOfWork _unitOfWork;
        private readonly IMapper _mapper;

        public GetAllTypeTractionsQueryHandler(IUnitOfWork unitOfWork, IMapper mapper)
        {
            _unitOfWork = unitOfWork;
            _mapper = mapper;
        }

        public async Task<List<TypeTractionVM>> Handle(GetAllTypeTractionsQuery request, CancellationToken cancellationToken)
        {
            if (!request.StatusVehicleId.HasValue)
            {
                var typeTraction = await _unitOfWork.Repository<TypeTraction>().GetAllAsync();
                if (!typeTraction.Any()) throw new NotFoundException("No hay tipos de tracción registradas");
                var typeTractionVMs = _mapper.Map<List<TypeTractionVM>>(typeTraction);

                return typeTractionVMs;
            }
            else
            {
                var vehicleParameters = new VehiclesWithRelatedDataSpecificationParams() { StatusVehicleId = request.StatusVehicleId };
                var spec = new VehiclesWithRelatedDataSpecification(vehicleParameters);
                var vehicles = _unitOfWork.Repository<Vehicle>().GetAllWithSpec(spec).Result.DistinctBy(x => x.TypeTractionId).ToList();

                List<TypeTractionVM> typeTractionVMs = new List<TypeTractionVM>();
                foreach (var item in vehicles)
                {
                    var typeTraction = await _unitOfWork.Repository<TypeTraction>().GetByIdAsync(item.TypeTractionId);
                    typeTractionVMs.Add(_mapper.Map<TypeTractionVM>(typeTraction));

                }

                return typeTractionVMs;

            }
        }
    }
}
