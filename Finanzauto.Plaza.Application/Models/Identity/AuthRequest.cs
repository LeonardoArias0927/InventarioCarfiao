using System.ComponentModel.DataAnnotations;

namespace Finanzauto.Plaza.Application.Models.Identity
{
    public class AuthRequest
    {
        [Required]
        public string IdentificationNumber { get; set; } = string.Empty;
        [Required]
        public string Password { get; set; } = string.Empty;

    }
}
