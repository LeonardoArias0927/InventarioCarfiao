using Finanzauto.Plaza.Application.Features.Shared.VMs;
using Finanzauto.Plaza.Domain;
using MediatR;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Finanzauto.Plaza.Application.Features.TypeRequests.Queries.GetUserTypeRequestsQuery
{
    public class GetUserTypeRequestsQuery : IRequest<List<UserTypeRequestVM>>
    {
        public string? UserId { get; set; }
        public int? TypeRequestId { get; set; }
    }
}
