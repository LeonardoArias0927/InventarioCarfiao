

namespace Finanzauto.Plaza.Application.Models.Identity
{
    public class JWTSettings
    {
        public string Key { get; set; }
        public string Issuer { get; set; }
        public string Audience { get; set; }
        public TimeSpan ExpireTime { get; set; }
        public int RefreshTokenCaracterLenght { get; set;}
        public int RefreshTokenDurationInDays { get; set; }

    }
}
