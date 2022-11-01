using AutoMapper;
using Finanzauto.Plaza.Application.Contracts.Persistence;
using Finanzauto.Plaza.Application.Exceptions;
using Finanzauto.Plaza.Application.Features.Shared.VMs;
using Finanzauto.Plaza.Application.Features.TypeTransmissions.Queries.GetAllTypeTransmissionsQuery;
using Finanzauto.Plaza.Domain;
using MediatR;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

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
            var typeTraction = await _unitOfWork.Repository<TypeTraction>().GetAllAsync();
            if (!typeTraction.Any()) throw new NotFoundException("No hay tipos de tracción registradas");
            var typeTractionVMs = _mapper.Map<List<TypeTractionVM>>(typeTraction);

            return typeTractionVMs;
        }
    }
}
