using AutoMapper;
using Finanzauto.Plaza.Application.Contracts.Persistence;
using Finanzauto.Plaza.Application.Exceptions;
using Finanzauto.Plaza.Application.Features.Shared.VMs;
using Finanzauto.Plaza.Application.Features.TypeFuels.Queries.GetAllTypeFuelsQuery;
using Finanzauto.Plaza.Domain;
using MediatR;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Finanzauto.Plaza.Application.Features.Terms.Queries.GetAllTermsQuery
{
    public class GetAllTermsQueryHandler : IRequestHandler<GetAllTermsQuery, List<TermVM>>
    {
        private readonly IUnitOfWork _unitOfWork;
        private readonly IMapper _mapper;

        public GetAllTermsQueryHandler(IUnitOfWork unitOfWork, IMapper mapper)
        {
            _unitOfWork = unitOfWork;
            _mapper = mapper;
        }

        public async Task<List<TermVM>> Handle(GetAllTermsQuery request, CancellationToken cancellationToken)
        {
            var terms = await _unitOfWork.Repository<Term>().GetAllAsync();
            if (!terms.Any()) throw new NotFoundException("No hay plazos registrados en el sistema.");
            var termsVMs = _mapper.Map<List<TermVM>>(terms);

            return termsVMs;
        }
    }
}
