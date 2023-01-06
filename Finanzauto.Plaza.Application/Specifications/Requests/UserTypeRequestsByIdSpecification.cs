using Finanzauto.Plaza.Application.Features.Shared.VMs;
using Finanzauto.Plaza.Domain;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Finanzauto.Plaza.Application.Specifications.Requests
{
    public class UserTypeRequestsByIdSpecification : BaseSpecification<UserTypeRequest>
    {
        public UserTypeRequestsByIdSpecification(string? userId,int? typeRequestId) : 
            base(i => (i.UserId == userId || String.IsNullOrEmpty(userId)) &&
                      (i.TypeRequestId == typeRequestId || !typeRequestId.HasValue))    
        { }
    }
}
