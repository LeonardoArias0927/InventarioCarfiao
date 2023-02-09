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
using System.Security.Cryptography.X509Certificates;
using System.Text;
using System.Threading.Tasks;

namespace Finanzauto.Plaza.Application.Features.Taxes.Queries.GetAllTaxesQuery
{
    public class GetAllTaxesQueryHandler : IRequestHandler<GetAllTaxesQuery, List<TaxVM>>
    {
        private readonly IUnitOfWork _unitOfWork;
        private readonly IMapper _mapper;

        public GetAllTaxesQueryHandler(IUnitOfWork unitOfWork, IMapper mapper)
        {
            _unitOfWork = unitOfWork;
            _mapper = mapper;
        }

        public async Task<List<TaxVM>> Handle(GetAllTaxesQuery request, CancellationToken cancellationToken)
        {
            var taxes = await _unitOfWork.Repository<Tax>().GetAllAsync();
            taxes = request.AddByDefault != null ? taxes.AsEnumerable().Select(x => new Tax() { Id = x.Id,AddByDefault = x.AddByDefault, DefaultValue = x.DefaultValue, MinValue = x.MinValue, MaxValue = x.MaxValue, Name = x.Name, Active = x.Active }).Where(x => x.AddByDefault == request.AddByDefault).ToList() : taxes;
            if (!taxes.Any()) return new List<TaxVM>();
            var taxesVMs = _mapper.Map<List<TaxVM>>(taxes);

            return taxesVMs;
        }
    }
}
