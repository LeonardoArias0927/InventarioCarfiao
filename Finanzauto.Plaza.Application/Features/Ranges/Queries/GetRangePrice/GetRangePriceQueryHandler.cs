using AutoMapper;
using Finanzauto.Plaza.Application.Contracts.Persistence;
using Finanzauto.Plaza.Application.Exceptions;
using Finanzauto.Plaza.Application.Features.Shared.VMs;
using Finanzauto.Plaza.Application.Features.Terms.Queries.GetAllTermsQuery;
using Finanzauto.Plaza.Application.Specifications.Vehicles;
using Finanzauto.Plaza.Domain;
using MediatR;

namespace Finanzauto.Plaza.Application.Features.Ranges.Queries.GetRangePrice
{
    public class GetRangePriceQueryHandler : IRequestHandler<GetRangePriceQuery, RangeVM>
    {
        private readonly IUnitOfWork _unitOfWork;
        private readonly IMapper _mapper;

        public GetRangePriceQueryHandler(IUnitOfWork unitOfWork, IMapper mapper)
        {
            _unitOfWork = unitOfWork;
            _mapper = mapper;
        }

        public async Task<RangeVM> Handle(GetRangePriceQuery request, CancellationToken cancellationToken)
        {
            var vehicleParameters = new VehiclesWithRelatedDataSpecificationParams() { StatusVehicleId = 10, PageSize = 30 };
            var spec = new VehiclesWithRelatedDataSpecification(vehicleParameters);
            var vehicles = await _unitOfWork.Repository<Vehicle>().GetAllWithSpec(spec);
            if (!vehicles.Any()) throw new NotFoundException("No hay precios registrados en el sistema.");

            RangeVM range = new RangeVM()
            {
                Min = (decimal)vehicles.OrderBy(o => o.GrossValue).FirstOrDefault(x => x.MonthlyFee > 0).MonthlyFee,
                Max = (decimal)vehicles.OrderByDescending(o => o.GrossValue).FirstOrDefault().MonthlyFee,
            };

            return range;
        }
    }
}
