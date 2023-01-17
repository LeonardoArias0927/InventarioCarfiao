using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Finanzauto.Plaza.Application.Models.Identity
{
    public class AuthResponse
    {
        public string UserId { get; set; }
        public string IdentityNumber { get; set; }  
        public string Token { get; set; }
        public string RefreshToken { get;set; }
        public string RoleName { get;set; }
        public string RoleId { get;set; }
        //public List<string>? RoleList { get; set; }

    }
}
