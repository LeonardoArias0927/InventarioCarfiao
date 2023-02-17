using AutoMapper;
using Finanzauto.Plaza.Application.Contracts.Persistence;
using Finanzauto.Plaza.Application.Exceptions;
using Finanzauto.Plaza.Application.Features.Shared.VMs;
using Finanzauto.Plaza.Application.Specifications.Vehicles;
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
            try
            {
                var vehicleParameters = new VehiclesWithRelatedDataSpecificationParams() { StatusVehicleId = 10, PageSize = 30 };
                var spec = new VehiclesWithRelatedDataSpecification(vehicleParameters);
                var brands = _unitOfWork.Repository<Vehicle>().GetAllWithSpec(spec).Result.DistinctBy(x => x.BrandId).AsEnumerable().Select(x => new BrandVM()
                {
                    Id = x.BrandId,
                    Name = x.Brand
                }).ToList();

                if (!brands.Any()) return new List<BrandVM>();
                return brands;
            }
            catch (Exception ex)
            {

                throw ex;
            }
           
        }
    }
}
