using System.Threading.RateLimiting;

namespace Finanzauto.Plaza.API.Configuration
{
    // Límites por IP de los endpoints anónimos que reenvían a APIs externas con nuestra clave
    // ponytail: contadores en memoria y por IP; si hay varias instancias o un balanceador delante, configurar ForwardedHeaders y un límite compartido
    public static class RateLimitingConfiguration
    {
        public const string Catalogs = "catalogos";
        public const string EthicsReport = "denuncia";

        public static IServiceCollection AddExternalApiRateLimiting(this IServiceCollection services) =>
            services.AddRateLimiter(options =>
            {
                options.RejectionStatusCode = StatusCodes.Status429TooManyRequests;
                AddPerIp(Catalogs, 300, TimeSpan.FromMinutes(1));
                AddPerIp(EthicsReport, 5, TimeSpan.FromMinutes(10));

                void AddPerIp(string policy, int permits, TimeSpan window) =>
                    options.AddPolicy(policy, context => RateLimitPartition.GetFixedWindowLimiter(
                        context.Connection.RemoteIpAddress?.ToString() ?? "unknown",
                        _ => new FixedWindowRateLimiterOptions { PermitLimit = permits, Window = window }));
            });
    }
}
