using AutoMapper;
using Finanzauto.Plaza.Application.Contracts.Persistence;
using Finanzauto.Plaza.Application.Exceptions;
using Finanzauto.Plaza.Application.Features.Shared.VMs;
using Finanzauto.Plaza.Application.Specifications.Vehicles;
using Finanzauto.Plaza.Domain;
using MediatR;


namespace Finanzauto.Plaza.Application.Features.TypeTransmissions.Queries.GetAllTypeTransmissionsQuery
{
    public class GetAllTypeTransmissionsQueryHandler : IRequestHandler<GetAllTypeTransmissionsQuery, List<TypeTransmissionVM>>
    {
        private readonly IUnitOfWork _unitOfWork;
        private readonly IMapper _mapper;

        public GetAllTypeTransmissionsQueryHandler(IUnitOfWork unitOfWork, IMapper mapper)
        {
            _unitOfWork = unitOfWork;
            _mapper = mapper;
        }

        public async Task<List<TypeTransmissionVM>> Handle(GetAllTypeTransmissionsQuery request, CancellationToken cancellationToken)
        {
            if (!request.StatusVehicleId.HasValue)
            {
                var typeTransmission = await _unitOfWork.Repository<TypeTransmission>().GetAllAsync();
                if (!typeTransmission.Any()) throw new NotFoundException("No hay tipos de carrocerías registradas");
                var typeTransmissionVMs = _mapper.Map<List<TypeTransmissionVM>>(typeTransmission);

                return typeTransmissionVMs;
            }
            else
            {
                var vehicleParameters = new VehiclesWithRelatedDataSpecificationParams() { StatusVehicleId = request.StatusVehicleId };
                var spec = new VehiclesWithRelatedDataSpecification(vehicleParameters);
                var vehicles = _unitOfWork.Repository<Vehicle>().GetAllWithSpec(spec).Result.DistinctBy(x => x.TypeTransmissionId).ToList();

                List<TypeTransmissionVM> typeTransmissionVMs = new List<TypeTransmissionVM>();
                foreach (var item in vehicles)
                {
                    var typeTransmission = await _unitOfWork.Repository<TypeTransmission>().GetByIdAsync(item.TypeTransmissionId);
                    typeTransmissionVMs.Add(_mapper.Map<TypeTransmissionVM>(typeTransmission));

                }

                return typeTransmissionVMs;

            }
        }
    }
}
