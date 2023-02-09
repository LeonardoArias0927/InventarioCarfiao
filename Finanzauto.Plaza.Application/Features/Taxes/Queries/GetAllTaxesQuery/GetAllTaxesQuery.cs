using Finanzauto.Plaza.Application.Features.Shared.VMs;
using MediatR;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Finanzauto.Plaza.Application.Features.Taxes.Queries.GetAllTaxesQuery
{
    public class GetAllTaxesQuery : IRequest<List<TaxVM>>
    {
        public bool? AddByDefault { get; set; }

        public GetAllTaxesQuery(bool? addByDefault)
        {
            AddByDefault = addByDefault;
        }
    }
}
