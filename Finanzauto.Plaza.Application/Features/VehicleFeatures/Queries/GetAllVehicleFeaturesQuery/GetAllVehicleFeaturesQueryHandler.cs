using AutoMapper;
using Finanzauto.Plaza.Application.Contracts.Persistence;
using Finanzauto.Plaza.Application.Exceptions;
using Finanzauto.Plaza.Application.Features.Shared.VMs;
using Finanzauto.Plaza.Domain;
using MediatR;

namespace Finanzauto.Plaza.Application.Features.VehicleFeatures.Queries.GetAllVehicleFeaturesQuery
{
    public class GetAllVehicleFeaturesQueryHandler : IRequestHandler<GetAllVehicleFeaturesQuery, List<FeatureVM>>
    {
        private readonly IUnitOfWork _unitOfWork;
        private readonly IMapper _mapper;

        public GetAllVehicleFeaturesQueryHandler(IUnitOfWork unitOfWork, IMapper mapper)
        {
            _unitOfWork = unitOfWork;
            _mapper = mapper;
        }

        public async Task<List<FeatureVM>> Handle(GetAllVehicleFeaturesQuery request, CancellationToken cancellationToken)
        {
            var features = _unitOfWork.Repository<Feature>().GetAllAsync().Result;
            if (!features.Any()) throw new NotFoundException("No hay clases registrados");

            return _mapper.Map<List<FeatureVM>>(features);
        }


    }
}
