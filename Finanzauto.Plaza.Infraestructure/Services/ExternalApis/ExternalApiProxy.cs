using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.Logging;

using System.Text;

namespace Finanzauto.Plaza.Infrastructure.Services.ExternalApis
{
    public sealed record ExternalApiResponse(int StatusCode, string Body, string ContentType = "application/json");

    // Reenvía llamadas a APIs externas agregando la x-api-key, para que la clave no viaje al navegador (pentest H-03).
    // BaseUrl y ApiKey salen de P.Configurations (ExternalApis:{api}:...) y se leen en cada llamada: rotar no requiere reinicio.
    public sealed class ExternalApiProxy
    {
        public const string MasterServices = "MasterServices";
        public const string EthicsHotline = "EthicsHotline";

        private readonly HttpClient _httpClient;
        private readonly IConfiguration _configuration;
        private readonly ILogger<ExternalApiProxy> _logger;

        public ExternalApiProxy(HttpClient httpClient, IConfiguration configuration, ILogger<ExternalApiProxy> logger)
        {
            _httpClient = httpClient;
            _configuration = configuration;
            _logger = logger;
        }

        public async Task<ExternalApiResponse> SendAsync(string api, HttpMethod method, string[] segments,
            Dictionary<string, string?>? query = null, string? jsonBody = null, CancellationToken cancellationToken = default)
        {
            // Un segmento "." o ".." saldría de la ruta permitida llevando nuestra clave
            if (segments.Any(s => s is "" or "." or ".."))
                return Error(400, "Parámetro de ruta no válido");

            var baseUrl = _configuration[$"ExternalApis:{api}:BaseUrl"]?.Trim().TrimEnd('/');
            var apiKey = _configuration[$"ExternalApis:{api}:ApiKey"]?.Trim();

            if (string.IsNullOrEmpty(apiKey) || !Uri.TryCreate(baseUrl, UriKind.Absolute, out _))
            {
                _logger.LogError("Falta la configuración ExternalApis:{Api} (BaseUrl/ApiKey)", api);
                return Error(503, "El servicio externo no está configurado");
            }

            var path = string.Join('/', segments.Select(Uri.EscapeDataString));
            var queryString = string.Join('&', (query ?? [])
                .Where(q => q.Value is not null)
                .Select(q => $"{q.Key}={Uri.EscapeDataString(q.Value!)}"));

            using var request = new HttpRequestMessage(method, $"{baseUrl}/{path}{(queryString.Length > 0 ? "?" : "")}{queryString}");
            request.Headers.TryAddWithoutValidation("x-api-key", apiKey);
            if (jsonBody is not null)
                request.Content = new StringContent(jsonBody, Encoding.UTF8, "application/json");

            try
            {
                using var response = await _httpClient.SendAsync(request, cancellationToken);
                var status = (int)response.StatusCode;

                // 401/403 es problema de nuestra clave: devolverlo haría creer al front que venció la sesión del usuario
                if (status is >= 300 and < 400 or 401 or 403 or >= 500)
                {
                    _logger.LogError("{Api} respondió {StatusCode} a {Method} {Path}", api, status, method, path);
                    return Error(502, "El servicio externo no está disponible");
                }

                return new ExternalApiResponse(status,
                    await response.Content.ReadAsStringAsync(cancellationToken),
                    response.Content.Headers.ContentType?.ToString() ?? "application/json");
            }
            catch (Exception ex) when (ex is HttpRequestException or TaskCanceledException && !cancellationToken.IsCancellationRequested)
            {
                _logger.LogError(ex, "Sin respuesta de {Api} en {Method} {Path}", api, method, path);
                return Error(502, "El servicio externo no está disponible");
            }
        }

        private static ExternalApiResponse Error(int statusCode, string message) =>
            new(statusCode, $"{{\"statusCode\":{statusCode},\"message\":\"{message}\"}}");
    }
}
