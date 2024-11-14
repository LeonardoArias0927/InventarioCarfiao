using AutoMapper;
using Finanzauto.Plaza.Application.Contracts.Persistence;
using Finanzauto.Plaza.Application.Exceptions;
using Finanzauto.Plaza.Application.Features.Shared.VMs;
using Finanzauto.Plaza.Application.Specifications.Vehicles;
using Finanzauto.Plaza.Domain;
using MediatR;

namespace Finanzauto.Plaza.Application.Features.Models.Queries.GetAllModelsQuery
{
    public class GetAllModelsQueryHandler : IRequestHandler<GetAllModelsQuery, List<ModelVM>>
    {
        private readonly IUnitOfWork _unitOfWork;
        private readonly IMapper _mapper;

        public GetAllModelsQueryHandler(IUnitOfWork unitOfWork, IMapper mapper)
        {
            _unitOfWork = unitOfWork;
            _mapper = mapper;
        }

        public async Task<List<ModelVM>> Handle(GetAllModelsQuery request, CancellationToken cancellationToken)
        {
            var vehicleParameters = new VehiclesWithRelatedDataSpecificationParams() { StatusVehicleIds = new int[2] { 10, 9 }, PageSize = 30 };
            var spec = new VehiclesWithRelatedDataSpecification(vehicleParameters);

            List<ModelVM> models = _unitOfWork.Repository<Vehicle>().GetAllWithSpec(spec).Result
                //Valida si el "Model" no es null
                .Where(x => x.Model is not null)
                //Valida si la conversión de "Model" a "Int" es posible
                .Where(x => Int32.TryParse(x.Model, out var result))
                .DistinctBy(x => x.ModelId)
                .AsEnumerable().Select(x => new ModelVM()
            {
                Id = x.ModelId,
                Name = Int32.Parse(x.Model)
            }).ToList();

            if (!models.Any()) return new List<ModelVM>();

            return models.OrderByDescending(x => x.Name).ToList();
        }
    }


}
