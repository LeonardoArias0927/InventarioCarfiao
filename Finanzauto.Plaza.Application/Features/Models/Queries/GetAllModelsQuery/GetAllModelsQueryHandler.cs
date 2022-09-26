using AutoMapper;
using Finanzauto.Plaza.Application.Contracts.Persistence;
using Finanzauto.Plaza.Application.Exceptions;
using Finanzauto.Plaza.Application.Features.Classes.Queries.GetAllClassesQuery;
using Finanzauto.Plaza.Application.Features.Shared.VMs;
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
            List<ModelVM> models = _unitOfWork.Repository<Vehicle>().GetAllAsync().Result.DistinctBy(x => x.ModelId).AsEnumerable().Select(x => new ModelVM()
            {
                Id = x.ModelId,
                Name = x.Model
            }).ToList();

            if (!models.Any()) throw new NotFoundException("No hay modelos registrados");

            return models;
        }
    }


}
