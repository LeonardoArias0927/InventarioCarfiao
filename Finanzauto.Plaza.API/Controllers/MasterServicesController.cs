using Finanzauto.Plaza.API.Configuration;
using Finanzauto.Plaza.Infrastructure.Services.ExternalApis;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.RateLimiting;

namespace Finanzauto.Plaza.API.Controllers
{
    // Intermediario de los catálogos de MasterServices. Solo las rutas que usa el sitio (nunca un proxy genérico).
    [AllowAnonymous] // público: formularios del sitio
    [EnableRateLimiting(RateLimitingConfiguration.Catalogs)]
    [ApiController]
    [Route("api/[Controller]")]
    public class MasterServicesController : ControllerBase
    {
        private readonly ExternalApiProxy _proxy;

        public MasterServicesController(ExternalApiProxy proxy) => _proxy = proxy;

        [HttpGet("IdentificationType")]
        [HttpGet("Department")]
        [HttpGet("Occupation")]
        [HttpGet("MaritalStatus")]
        [HttpGet("ResidenceType")]
        [HttpGet("Profession")]
        [HttpGet("ContractType")]
        [HttpGet("InternationalBusiness")]
        [HttpGet("AccountType")]
        [HttpGet("GoodType")]
        [HttpGet("InitialPaymentOrigin")]
        [HttpGet("EconomicSector")]
        [HttpGet("VehicleBrand")]
        public Task<ContentResult> GetCatalog(CancellationToken cancellationToken) =>
            Forward([Request.Path.Value!.TrimEnd('/').Split('/')[^1]], null, cancellationToken);

        [HttpGet("Municipality")]
        public Task<ContentResult> GetMunicipalities([FromQuery] string? departamentId, CancellationToken cancellationToken) =>
            Forward(["Municipality"], new() { ["departamentId"] = departamentId }, cancellationToken);

        [HttpGet("EconomicClass")]
        public Task<ContentResult> GetEconomicClasses([FromQuery] string? economicSectorId, CancellationToken cancellationToken) =>
            Forward(["EconomicClass"], new() { ["economicSectorId"] = economicSectorId }, cancellationToken);

        [HttpGet("VehicleClass")]
        public Task<ContentResult> GetVehicleClasses([FromQuery] string? brandId, CancellationToken cancellationToken) =>
            Forward(["VehicleClass"], new() { ["brandId"] = brandId }, cancellationToken);

        [HttpGet("VehicleType/{classId}/{brandId}")]
        public Task<ContentResult> GetVehicleLines(string classId, string brandId, CancellationToken cancellationToken) =>
            Forward(["VehicleType", classId, brandId], null, cancellationToken);

        [HttpGet("VehicleType/{fasecoldaCode}")]
        public Task<ContentResult> GetByFasecolda(string fasecoldaCode, CancellationToken cancellationToken) =>
            Forward(["VehicleType", fasecoldaCode], null, cancellationToken);

        [HttpGet("VehicleModel/{lineId}")]
        public Task<ContentResult> GetVehicleModels(string lineId, CancellationToken cancellationToken) =>
            Forward(["VehicleModel", lineId], null, cancellationToken);

        private async Task<ContentResult> Forward(string[] segments, Dictionary<string, string?>? query, CancellationToken cancellationToken)
        {
            var response = await _proxy.SendAsync(ExternalApiProxy.MasterServices, HttpMethod.Get, segments, query,
                cancellationToken: cancellationToken);

            return new ContentResult { StatusCode = response.StatusCode, Content = response.Body, ContentType = response.ContentType };
        }
    }
}
