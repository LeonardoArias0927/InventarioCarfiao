using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Finanzauto.Plaza.Application.Models.Identity
{
    public class RegistrationResponse
    {
        public string UserId { get; set; }
        public string IdentityNumber { get; set; }
        public string Token { get; set; }
        public string RefreshToken { get; set; }
        public List<string> RoleList { get; set; }
    }
}
