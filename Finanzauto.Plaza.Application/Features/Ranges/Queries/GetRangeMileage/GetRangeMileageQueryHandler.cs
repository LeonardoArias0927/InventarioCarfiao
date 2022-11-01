using AutoMapper;
using Finanzauto.Plaza.Application.Contracts.Persistence;
using Finanzauto.Plaza.Application.Exceptions;
using Finanzauto.Plaza.Application.Features.Shared.VMs;
using Finanzauto.Plaza.Application.Features.Terms.Queries.GetAllTermsQuery;
using Finanzauto.Plaza.Domain;
using MediatR;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Finanzauto.Plaza.Application.Features.Ranges.Queries.GetRangeMileage
{
    public class GetRangeMileageQueryHandler : IRequestHandler<GetRangeMileageQuery, RangeVM>  
    {
        private readonly IUnitOfWork _unitOfWork;
        private readonly IMapper _mapper;

        public GetRangeMileageQueryHandler(IUnitOfWork unitOfWork, IMapper mapper)
        {
            _unitOfWork = unitOfWork;
            _mapper = mapper;
        }

        public async Task<RangeVM> Handle(GetRangeMileageQuery request, CancellationToken cancellationToken)
        {
            var vehicles = await _unitOfWork.Repository<Vehicle>().GetAllAsync();
            if (!vehicles.Any()) throw new NotFoundException("No hay kilometrages registrados en el sistema.");

            RangeVM range = new RangeVM()
            {
                Min = vehicles.OrderBy(o => o.Mileage).FirstOrDefault().RealValue.ToString(),
                Max = vehicles.OrderByDescending(o => o.Mileage).FirstOrDefault().RealValue.ToString(),
            };

            return range;
        }
    }
}
