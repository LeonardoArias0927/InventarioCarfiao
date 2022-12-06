using Finanzauto.Plaza.Domain.Common;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Finanzauto.Plaza.Domain
{
    public class UserTypeRequest : BaseDomainModel
    {
        public Guid UserId { get; set; }   
        public int TypeRequestId { get; set; }
        public virtual TypeRequest TypeRequest { get; set; }


    }
}
