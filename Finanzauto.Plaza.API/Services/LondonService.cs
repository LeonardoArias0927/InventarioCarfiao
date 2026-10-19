using Finanzauto.Plaza.Application.Contracts.Services;
using Finanzauto.Plaza.Application.Exceptions;
using Finanzauto.Plaza.Application.Features.Configurations.Queries.GetConfigurationByKey;

using MediatR;

using System.Net;
using System.Net.Http.Headers;
using System.Text;
using System.Text.Json;

namespace Finanzauto.Plaza.API.Services
{
    public class LondonService : ILondonService
    {
        private readonly HttpClient _httpClient;
        private readonly IServiceProvider _serviceProvider;
        private readonly ILogger<LondonService> _logger;
        private readonly SemaphoreSlim _loginLock = new(1, 1);

        private string? _baseUrl;
        private string? _accessToken;
        private DateTime _tokenExpiresAtUtc = DateTime.MinValue;

        public LondonService(HttpClient httpClient, IServiceProvider serviceProvider, ILogger<LondonService> logger)
        {
            _httpClient = httpClient;
            _serviceProvider = serviceProvider;
            _logger = logger;
        }

        private async Task<string?> GetConfigAsync(string key)
        {
            using var scope = _serviceProvider.CreateScope();
            var mediator = scope.ServiceProvider.GetRequiredService<IMediator>();
            try
            {
                return (await mediator.Send(new GetConfigurationByKeyQuery(key)))?.Value;
            }
            catch (NotFoundException)
            {
                return null;
            }
        }

        private async Task EnsureCredentialsAsync()
        {
            if (!string.IsNullOrWhiteSpace(_baseUrl))
                return;

            _baseUrl = (await GetConfigAsync("LondonApiBaseUrl"))?.TrimEnd('/');
            var userName = await GetConfigAsync("LondonApiUserName");
            var password = await GetConfigAsync("LondonApiPassword");

            if (string.IsNullOrWhiteSpace(_baseUrl) || string.IsNullOrWhiteSpace(userName) || string.IsNullOrWhiteSpace(password))
                throw new BadRequestException("La integración con London no está configurada (LondonApiBaseUrl/LondonApiUserName/LondonApiPassword en Configurations).");

            _httpClient.DefaultRequestHeaders.Clear();
            _userName = userName;
            _password = password;
        }

        private string? _userName;
        private string? _password;

        private async Task<string> GetTokenAsync(CancellationToken cancellationToken)
        {
            await EnsureCredentialsAsync();

            if (_accessToken is not null && DateTime.UtcNow < _tokenExpiresAtUtc.AddMinutes(-1))
                return _accessToken;

            await _loginLock.WaitAsync(cancellationToken);
            try
            {
                if (_accessToken is not null && DateTime.UtcNow < _tokenExpiresAtUtc.AddMinutes(-1))
                    return _accessToken;

                var body = JsonSerializer.Serialize(new { userName = _userName, password = _password });
                var response = await _httpClient.PostAsync(
                    $"{_baseUrl}/api/v1/external/login",
                    new StringContent(body, Encoding.UTF8, "application/json"),
                    cancellationToken);

                if (!response.IsSuccessStatusCode)
                    throw new BadRequestException($"No fue posible autenticar contra London ({(int)response.StatusCode})");

                using var doc = JsonDocument.Parse(await response.Content.ReadAsStringAsync(cancellationToken));
                var root = doc.RootElement;

                _accessToken = root.TryGetProperty("accessToken", out var token) ? token.GetString()
                    : root.TryGetProperty("token", out var altToken) ? altToken.GetString()
                    : throw new BadRequestException("La respuesta de login de London no contiene accessToken");

                _tokenExpiresAtUtc = root.TryGetProperty("expiresAtUtc", out var exp) && exp.TryGetDateTime(out var expDate)
                    ? expDate
                    : root.TryGetProperty("expiresInMinutes", out var mins) && mins.TryGetInt64(out var minutes)
                        ? DateTime.UtcNow.AddMinutes(minutes)
                        : DateTime.UtcNow.AddMinutes(15);

                return _accessToken!;
            }
            finally
            {
                _loginLock.Release();
            }
        }

        public async Task<JsonElement> GetVehicleByPlateAsync(string licensePlate, CancellationToken cancellationToken = default)
        {
            return await GetJsonAsync($"{await GetBaseUrlAsync(cancellationToken)}/api/v1/external/vehicle/{Uri.EscapeDataString(licensePlate)}", $"el vehículo con placa {licensePlate}", cancellationToken);
        }

        public async Task<JsonElement> GetVehicleAuditLogsAsync(string licensePlate, int pageIndex, int pageSize, CancellationToken cancellationToken = default)
        {
            var baseUrl = await GetBaseUrlAsync(cancellationToken);
            var url = $"{baseUrl}/api/v1/external/vehicle/{Uri.EscapeDataString(licensePlate)}/audit-logs?pageIndex={pageIndex}&pageSize={pageSize}";

            return await GetJsonAsync(url, $"los audit-logs del vehículo {licensePlate}", cancellationToken);
        }

        private async Task<string> GetBaseUrlAsync(CancellationToken cancellationToken)
        {
            await GetTokenAsync(cancellationToken);
            return _baseUrl!;
        }

        private async Task<JsonElement> GetJsonAsync(string url, string resourceDescription, CancellationToken cancellationToken)
        {
            var token = await GetTokenAsync(cancellationToken);

            var response = await SendWithTokenAsync(url, token, cancellationToken);

            if (response.StatusCode == HttpStatusCode.Unauthorized)
            {
                _accessToken = null;
                _tokenExpiresAtUtc = DateTime.MinValue;
                token = await GetTokenAsync(cancellationToken);
                response = await SendWithTokenAsync(url, token, cancellationToken);
            }

            if (response.StatusCode == HttpStatusCode.NotFound)
                throw new NotFoundException($"No se encontró {resourceDescription} en London");

            response.EnsureSuccessStatusCode();

            var json = await response.Content.ReadAsStringAsync(cancellationToken);
            return JsonDocument.Parse(json).RootElement.Clone();
        }

        private async Task<HttpResponseMessage> SendWithTokenAsync(string url, string token, CancellationToken cancellationToken)
        {
            using var request = new HttpRequestMessage(HttpMethod.Get, url);
            request.Headers.Authorization = new AuthenticationHeaderValue("Bearer", token);
            return await _httpClient.SendAsync(request, cancellationToken);
        }
    }
}
