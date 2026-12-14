using Finanzauto.Plaza.API.Configuration;
using Finanzauto.Plaza.API.Filters;
using Finanzauto.Plaza.Infrastructure.Services.ExternalApis;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.RateLimiting;
using System.Text.Json;

namespace Finanzauto.Plaza.API.Controllers
{
    // Intermediario de la línea ética para el formulario público del sitio
    [AllowAnonymous]
    [EnableRateLimiting(RateLimitingConfiguration.Catalogs)]
    [ApiController]
    [Route("api/[Controller]")]
    public class EthicsHotlineController : ControllerBase
    {
        public const string ReportPath = "/api/EthicsHotline/report";

        private readonly ExternalApiProxy _proxy;

        public EthicsHotlineController(ExternalApiProxy proxy) => _proxy = proxy;

        [HttpGet("reportTypes")]
        public Task<ContentResult> GetReportTypes(CancellationToken cancellationToken) =>
            Forward(HttpMethod.Get, ["reportTypes"], null, cancellationToken);

        [HttpGet("complainantTypes")]
        public Task<ContentResult> GetComplainantTypes(CancellationToken cancellationToken) =>
            Forward(HttpMethod.Get, ["complainantTypes"], null, cancellationToken);

        [HttpGet("consultDepartments")]
        public Task<ContentResult> GetDepartments(CancellationToken cancellationToken) =>
            Forward(HttpMethod.Get, ["consultDepartments"], null, cancellationToken);

        [HttpGet("checkCities/{city}")]
        public Task<ContentResult> GetCities(string city, CancellationToken cancellationToken) =>
            Forward(HttpMethod.Get, ["checkCities", city], null, cancellationToken);

        // JsonElement: se reenvía tal como llega (el front envía PascalCase)
        [HttpPost("report")]
        [EnableRateLimiting(RateLimitingConfiguration.EthicsReport)]
        [RequestSizeLimit(64 * 1024)]
        [SensitiveBody]
        public async Task<ActionResult> PostReport([FromBody] JsonElement body, CancellationToken cancellationToken)
        {
            if (body.ValueKind != JsonValueKind.Object
                || !body.TryGetProperty("report", out var report) || report.ValueKind != JsonValueKind.Object)
                return BadRequest("El cuerpo debe incluir el objeto 'report'");

            return await Forward(HttpMethod.Post, ["report"], body.GetRawText(), cancellationToken);
        }

        private async Task<ContentResult> Forward(HttpMethod method, string[] segments, string? jsonBody, CancellationToken cancellationToken)
        {
            var response = await _proxy.SendAsync(ExternalApiProxy.EthicsHotline, method,
                ["api", "EthicsHotline", .. segments], jsonBody: jsonBody, cancellationToken: cancellationToken);

            return new ContentResult { StatusCode = response.StatusCode, Content = response.Body, ContentType = response.ContentType };
        }
    }
}
