using Finanzauto.Plaza.Domain.Common;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Finanzauto.Plaza.Application.Models.Identity
{
    public class PasswordRecovery : BaseDomainModel
    {
        public Guid RecoveryId { get; set; }
        public string Email { get; set; }
        public bool IsUsed { get; set; } = false;
        public string? ResetToken { get; set; }
        public DateTime? ExpirationDate { get; set; }
    }
}
