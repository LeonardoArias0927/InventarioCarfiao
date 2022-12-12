using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Finanzauto.Plaza.Application.Features.Shared.VMs
{
    public class UserTypeRequestVM
    {
        public int Id { get; set; }
        public string UserId { get; set; }
        public string? UserName { get; set; }
        public int TypeRequestId { get; set; }
        public string? TypeRequest { get; set; }
        public bool Active { get; set; }
    }
}
