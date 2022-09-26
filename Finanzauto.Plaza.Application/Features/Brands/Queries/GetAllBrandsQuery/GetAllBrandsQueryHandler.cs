using AutoMapper;
using Finanzauto.Plaza.Application.Contracts.Persistence;
using Finanzauto.Plaza.Application.Exceptions;
using Finanzauto.Plaza.Application.Features.Shared.VMs;
using Finanzauto.Plaza.Application.Features.Vehicles.Queries.GetAllVehiclesQuery;
using Finanzauto.Plaza.Application.Specifications.Images;
using Finanzauto.Plaza.Domain;
using MediatR;


namespace Finanzauto.Plaza.Application.Features.Brands.Queries.GetAllBrandsQuery
{
    public class GetAllBrandsQueryHandler : IRequestHandler<GetAllBrandsQuery, List<BrandVM>>
    {
        private readonly IUnitOfWork _unitOfWork;
        private readonly IMapper _mapper;

        public GetAllBrandsQueryHandler(IUnitOfWork unitOfWork, IMapper mapper)
        {
            _unitOfWork = unitOfWork;
            _mapper = mapper;
        }

        public async Task<List<BrandVM>> Handle(GetAllBrandsQuery request, CancellationToken cancellationToken)
        {
            var brands = _unitOfWork.Repository<Vehicle>().GetAllAsync().Result.DistinctBy(x => x.BrandId).AsEnumerable().Select(x => new BrandVM()
            {
                Id = x.BrandId,
                Name = x.Brand
            }).ToList();

            if (!brands.Any()) throw new NotFoundException("No hay marcas registrados");
            
            return brands;
        }
    }
}
