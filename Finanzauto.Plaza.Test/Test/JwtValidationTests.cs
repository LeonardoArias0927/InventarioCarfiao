using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;

using Finanzauto.Plaza.Identity;

using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Authorization.Infrastructure;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Options;
using Microsoft.IdentityModel.Tokens;

using NUnit.Framework;

namespace Finanzauto.Plaza.Test.Test
{
    // Regresión H-02 (pentest): no se aceptan tokens forjados con la clave vieja ni sin iss/aud/alg esperados
    public class JwtValidationTests
    {
        private const string NewKey = "test-key-solo-para-pruebas-0123456789-abcdefghijklmnopqrstuvwxyz"; // 64 bytes
        private const string OldKey = "bd6c61d4-0e3d-4b64-9f6e-8c4083d6e961"; // clave expuesta en el reporte

        private static TokenValidationParameters BuildParameters(string? key) =>
            BuildServices(key).GetRequiredService<TokenValidationParameters>();

        private static ServiceProvider BuildServices(string? key)
        {
            var settings = new Dictionary<string, string?>
            {
                ["JwtSettings:Issuer"] = "PlazaProject",
                ["JwtSettings:Audience"] = "PlazaProjectUsers",
            };
            if (key != null) settings["JwtSettings:Key"] = key;

            var configuration = new ConfigurationBuilder().AddInMemoryCollection(settings).Build();
            var services = new ServiceCollection();
            services.ConfigureIdentityServices(configuration);
            return services.BuildServiceProvider();
        }

        [NUnit.Framework.Test]
        public void Endpoints_without_attributes_require_an_authenticated_user()
        {
            var policy = BuildServices(NewKey).GetRequiredService<IOptions<AuthorizationOptions>>().Value.FallbackPolicy;

            Assert.That(policy?.Requirements, Has.Some.InstanceOf<DenyAnonymousAuthorizationRequirement>());
        }

        private static string Token(string key, string alg = SecurityAlgorithms.HmacSha256,
            string? issuer = "PlazaProject", string? audience = "PlazaProjectUsers")
        {
            var descriptor = new SecurityTokenDescriptor
            {
                Subject = new ClaimsIdentity([new Claim("Id", "poc-admin"), new Claim(ClaimTypes.Role, "Administrator")]),
                Expires = DateTime.UtcNow.AddMinutes(20),
                Issuer = issuer,
                Audience = audience,
                SigningCredentials = new SigningCredentials(new SymmetricSecurityKey(Encoding.UTF8.GetBytes(key)), alg)
            };
            var handler = new JwtSecurityTokenHandler();
            return handler.WriteToken(handler.CreateToken(descriptor));
        }

        private static bool IsValid(string token, TokenValidationParameters parameters)
        {
            try { new JwtSecurityTokenHandler().ValidateToken(token, parameters, out _); return true; }
            catch (SecurityTokenException) { return false; }
        }

        [NUnit.Framework.Test]
        public void Startup_fails_without_key_or_with_weak_key()
        {
            Assert.Throws<InvalidOperationException>(() => BuildParameters(null));
            Assert.Throws<InvalidOperationException>(() => BuildParameters(OldKey)); // GUID = 36 caracteres
        }

        [NUnit.Framework.Test]
        public void Rejects_forged_and_malformed_tokens_and_accepts_legit()
        {
            var parameters = BuildParameters(NewKey);

            Assert.That(IsValid(Token(NewKey), parameters), Is.True, "token legítimo");
            Assert.That(IsValid(Token(OldKey), parameters), Is.False, "PoC del reporte: clave vieja + rol Administrator");
            Assert.That(IsValid(Token(NewKey, issuer: null, audience: null), parameters), Is.False, "sin iss/aud");
            Assert.That(IsValid(Token(NewKey, issuer: "Otro"), parameters), Is.False, "iss incorrecto");
            Assert.That(IsValid(Token(NewKey, audience: "Otra"), parameters), Is.False, "aud incorrecta");
            Assert.That(IsValid(Token(NewKey, SecurityAlgorithms.HmacSha512), parameters), Is.False, "alg HS512");
        }
    }
}
