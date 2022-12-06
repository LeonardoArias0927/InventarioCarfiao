using Finanzauto.Plaza.Application.Features.Shared.VMs;
using Finanzauto.Plaza.Domain;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Finanzauto.Plaza.Application.Specifications.Requests
{
    public class DetailRequestsByIdSpecification : BaseSpecification<DetailRequest>
    {
        public DetailRequestsByIdSpecification(int Id) : base(i => i.RequestId == Id)    
        { }
    }
}
