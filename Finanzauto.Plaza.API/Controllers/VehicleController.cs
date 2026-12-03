using Finanzauto.Plaza.API.Filters;
using Finanzauto.Plaza.Application.Contracts.Services;
using Finanzauto.Plaza.Application.Exceptions;
using Finanzauto.Plaza.Application.Features.Brands.Queries.GetAllBrandsQuery;
using Finanzauto.Plaza.Application.Features.Cities.Queries.GetAllCitiesQuery;
using Finanzauto.Plaza.Application.Features.Classes.Queries.GetAllClassesQuery;
using Finanzauto.Plaza.Application.Features.Conditions.Queries.GetAllConditionsQuery;
using Finanzauto.Plaza.Application.Features.Models.Queries.GetAllModelsQuery;
using Finanzauto.Plaza.Application.Features.Offices.Queries.GetAllOfficesQuery;
using Finanzauto.Plaza.Application.Features.Origins.Queries.GetAllOriginsQuery;
using Finanzauto.Plaza.Application.Features.Percents.Queries.GetAllPercentsQuery;
using Finanzauto.Plaza.Application.Features.Ranges.Queries.GetRangeMileage;
using Finanzauto.Plaza.Application.Features.Ranges.Queries.GetRangePrice;
using Finanzauto.Plaza.Application.Features.Services.Queries.GetAllServicesQuery;
using Finanzauto.Plaza.Application.Features.Shared.Queries;
using Finanzauto.Plaza.Application.Features.Shared.VMs;
using Finanzauto.Plaza.Application.Features.StatusVehicles.GetAllStatusVehiclesQuery;
using Finanzauto.Plaza.Application.Features.Terms.Queries.GetAllTermsQuery;
using Finanzauto.Plaza.Application.Features.TypeBodyworks.Queries.GetAllTypeBodyworksQuery;
using Finanzauto.Plaza.Application.Features.TypeEstimates.Command.CreateTypeEstimate;
using Finanzauto.Plaza.Application.Features.TypeEstimates.Command.UpdateTypeEstimate;
using Finanzauto.Plaza.Application.Features.TypeEstimates.Queries.GetAllTypeEstimatesQuery;
using Finanzauto.Plaza.Application.Features.TypeFuels.Queries.GetAllTypeFuelsQuery;
using Finanzauto.Plaza.Application.Features.TypeTractions.Queries.GetAllTypeTractionsQuery;
using Finanzauto.Plaza.Application.Features.TypeTransmissions.Queries.GetAllTypeTransmissionsQuery;
using Finanzauto.Plaza.Application.Features.Vehicles.Commands.CreateVehicle;
using Finanzauto.Plaza.Application.Features.Vehicles.Commands.CreateVehicleExternal;
using Finanzauto.Plaza.Application.Features.Vehicles.Commands.CreateVehicles;
using Finanzauto.Plaza.Application.Features.Vehicles.Commands.UpdateVehicle;
using Finanzauto.Plaza.Application.Features.Vehicles.Commands.UpdateVehicleStatus;
using Finanzauto.Plaza.Application.Features.Vehicles.Queries.GetVehicleById;
using Finanzauto.Plaza.Application.Features.Vehicles.Queries.GetVehiclePriceCalculator;
using Finanzauto.Plaza.Application.Features.Vehicles.Queries.GetVehicleRequestTotal;
using Finanzauto.Plaza.Application.Features.Vehicles.Queries.PaginationVehiclesByFilters;

using MediatR;

using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace Finanzauto.Plaza.API.Controllers
{
    [Authorize]
    [Route("api/[controller]")]
    [ApiController]
    public class VehicleController : ControllerBase
    {
        private readonly IMediator _mediator;
        private readonly IHttpContextAccessor _context;
        private readonly ILondonService _londonService;

        public VehicleController(IMediator mediator, IHttpContextAccessor context, ILondonService londonService)
        {
            _mediator = mediator;
            _context = context;
            _londonService = londonService;
        }

        [HttpGet("{id}")]
        [AllowAnonymous]
        [ApiKey]
        public async Task<ActionResult<VehicleVM>> GetVehicleById(Guid id)
        {
            return await _mediator.Send(new GetVehicleByIdQuery(id));
        }


        [AllowAnonymous]
        [HttpGet("GetVehiclesByFilters")]
        public async Task<ActionResult<PaginationVM<VehicleVM>>> GetVehiclesByFiters([FromQuery] PaginationVehiclesByFiltersQuery command)
        {
            return await _mediator.Send(command);
        }

        // ponytail: duplicado en POST del endpoint anterior. Todo sigue por query string como en el GET;
        // solo LicencePlatesExclude viaja por body porque puede exceder el límite de tamaño de la URL.
        [AllowAnonymous]
        [HttpPost("GetVehiclesByFilters")]
        public async Task<ActionResult<PaginationVM<VehicleVM>>> GetVehiclesByFitersPost([FromQuery] PaginationVehiclesByFiltersQuery command, [FromBody] List<string>? licencePlatesExclude)
        {
            if (licencePlatesExclude != null && licencePlatesExclude.Any())
                command.LicencePlatesExclude = string.Join(",", licencePlatesExclude);

            return await _mediator.Send(command);
        }

        [HttpPost("CreateVehicle")]
        public async Task<ActionResult<Guid>> CreateVehicle([FromBody] CreateVehicleCommand command)
        {
            //command.CreateBy = HttpContext.User.Claims.FirstOrDefault(d => d.Type.Equals(ClaimTypes.NameIdentifier.ToString()))?.Value;
            //command.CreateBy = _context.HttpContext!.User.Claims.FirstOrDefault(d => d.Type.Equals("nameIdentifier"))?.Value;
            return await _mediator.Send(command);
        }

        [HttpPost("CreateVehicleExternal")]
        public async Task<ActionResult> CreateVehicleExternal([FromBody] CreateVehicleExternalCommand command)
        {
            await _mediator.Send(command);

            return Ok();
        }

        [HttpPost("CreateVehicles")]
        public async Task<ActionResult<string>> CreateVehicles([FromBody] CreateVehiclesCommand command)
        {
            return await _mediator.Send(command);
        }

        [HttpPost("UpdateVehicle")]
        public async Task<ActionResult<Guid>> UpdateVehicle([FromBody] UpdateVehicleCommand command)
        {
            command.CreateBy = HttpContext.Items["User"].ToString();
            return await _mediator.Send(command);
        }

        [HttpPost("UpdateVehicleStatus")]
        public async Task<ActionResult<Guid>> UpdateVehicleStatus([FromBody] UpdateVehicleStatusCommand command)
        {
            return await _mediator.Send(command);
        }

        [AllowAnonymous]
        [HttpPost("GetVehiclePriceCalculator")]
        public async Task<ActionResult<PriceCalculatorVM>> GetVehiclePriceCalculator(GetVehiclePriceCalculatorQuery query)
        {
            return await _mediator.Send(query);
        }

        // Type List
        [HttpGet("GetAllOrigins")]
        [AllowAnonymous]
        [ApiKey]
        public async Task<ActionResult<OriginVM>> GetAllOrigins()
        {
            var Origins = await _mediator.Send(new GetAllOriginsQuery());
            return Ok(Origins);
        }

        [HttpGet("GetAllConditions")]
        [AllowAnonymous]
        [ApiKey]
        public async Task<ActionResult<ConditionVM>> GetAllConditions()
        {
            var Origins = await _mediator.Send(new GetAllConditionsQuery());
            return Ok(Origins);
        }

        [HttpGet("GetAllTypeBodyworks")]
        [AllowAnonymous]
        [ApiKey]
        public async Task<ActionResult<ConditionVM>> GetAllTypeBodyworks([FromQuery] int? StatusVehicleId)
        {
            var command = new GetAllTypeBodyworksQuery();
            command.StatusVehicleId = StatusVehicleId;
            var Origins = await _mediator.Send(command);
            return Ok(Origins);
        }

        [HttpGet("GetAllStatusVehicles")]
        [AllowAnonymous]
        [ApiKey]
        public async Task<ActionResult<ConditionVM>> GetAllStatusVehicles()
        {
            var Origins = await _mediator.Send(new GetAllStatusVehiclesQuery());
            return Ok(Origins);
        }

        [HttpGet("GetAllTypeTransmissions")]
        [AllowAnonymous]
        [ApiKey]
        public async Task<ActionResult<ConditionVM>> GetAllTypeTransmissions([FromQuery] int? StatusVehicleId)
        {
            var command = new GetAllTypeTransmissionsQuery();
            command.StatusVehicleId = StatusVehicleId;
            var Origins = await _mediator.Send(command);
            return Ok(Origins);
        }

        [HttpGet("GetAllTypeTractions")]
        [AllowAnonymous]
        [ApiKey]
        public async Task<ActionResult<ConditionVM>> GetAllTypeTractions([FromQuery] int? StatusVehicleId)
        {
            var command = new GetAllTypeTractionsQuery();
            command.StatusVehicleId = StatusVehicleId;
            var Origins = await _mediator.Send(command);
            return Ok(Origins);
        }

        [HttpGet("GetAllTypeFuels")]
        [AllowAnonymous]
        [ApiKey]
        public async Task<ActionResult<ConditionVM>> GetAllTypeFuels([FromQuery] int? StatusVehicleId)
        {
            var command = new GetAllTypeFuelsQuery();
            command.StatusVehicleId = StatusVehicleId;
            var Origins = await _mediator.Send(command);
            return Ok(Origins);
        }

        [HttpGet("GetAllTerms")]
        [AllowAnonymous]
        [ApiKey]
        public async Task<ActionResult<TermVM>> GetAllTerms()
        {
            var Terms = await _mediator.Send(new GetAllTermsQuery());
            return Ok(Terms);
        }

        [HttpGet("/api/Vehicle/GetAllModels")]
        [AllowAnonymous]
        [ApiKey]
        public async Task<ActionResult<List<ModelVM>>> GetAllModels()
        {
            var Models = await _mediator.Send(new GetAllModelsQuery());
            return Ok(Models);
        }

        [HttpGet("/api/Vehicle/GetAllBrands")]
        [AllowAnonymous]
        [ApiKey]
        public async Task<ActionResult<List<BrandVM>>> GetAllBrands()
        {
            var Brands = await _mediator.Send(new GetAllBrandsQuery());
            return Ok(Brands);
        }

        [HttpGet("/api/Vehicle/GetAllClasses")]
        [AllowAnonymous]
        [ApiKey]
        public async Task<ActionResult<List<ModelVM>>> GetAllClasses()
        {
            var Classes = await _mediator.Send(new GetAllClassesQuery());
            return Ok(Classes);
        }

        [HttpGet("GetRangeMileage")]
        [AllowAnonymous]
        [ApiKey]
        public async Task<ActionResult<List<RangeVM>>> GetRangeMileage()
        {
            var range = await _mediator.Send(new GetRangeMileageQuery());
            return Ok(range);
        }

        [HttpGet("GetRangePrice")]
        [AllowAnonymous]
        [ApiKey]
        public async Task<ActionResult<List<RangeVM>>> GetRangePrice()
        {
            var range = await _mediator.Send(new GetRangePriceQuery());
            return Ok(range);
        }

        [HttpGet("GetAllOffices")]
        [AllowAnonymous]
        [ApiKey]
        public async Task<ActionResult<List<RangeVM>>> GetAllOffices()
        {
            var range = await _mediator.Send(new GetAllOfficesQuery());
            return Ok(range);
        }

        [HttpGet("GetAllServices")]
        [AllowAnonymous]
        [ApiKey]
        public async Task<ActionResult<List<ServiceVM>>> GetAllServices()
        {
            var service = await _mediator.Send(new GetAllServicesQuery());
            return Ok(service);
        }

        [HttpGet("GetAllTypeEstimates")]
        [AllowAnonymous]
        [ApiKey]
        public async Task<ActionResult<List<TypeEstimateVM>>> GetAllTypeEstimates()
        {
            var service = await _mediator.Send(new GetAllTypeEstimatesQuery());
            return Ok(service);
        }

        [HttpPost("CreateTypeEstimate")]
        public async Task<ActionResult<string>> CreateTypeEstimate([FromBody] CreateTypeEstimateCommand command)
        {
            return await _mediator.Send(command);
        }

        [HttpPost("UpdateTypeEstimates")]
        public async Task<ActionResult<string>> UpdateTypeEstimates([FromBody] UpdateTypeEstimateCommand command)
        {
            return await _mediator.Send(command);
        }

        [HttpGet("GetAllCities")]
        [AllowAnonymous]
        [ApiKey]
        public async Task<ActionResult<List<CityVM>>> GetAllCities()
        {
            var cities = await _mediator.Send(new GetAllCitiesQuery());
            return Ok(cities);
        }

        [HttpGet("GetAllPercents")]
        [AllowAnonymous]
        [ApiKey]
        public async Task<ActionResult<List<PercentVM>>> GetAllPercents()
        {
            var cities = await _mediator.Send(new GetAllPercentsQuery());
            return Ok(cities);
        }

        [HttpGet("GetRate")]
        [AllowAnonymous]
        [ApiKey]
        public async Task<ActionResult<decimal>> GetRate()
        {
            decimal result = new PriceCalculatorVM(_mediator).getRate().Item1 * 100;
            return Ok(result);
        }

        [HttpGet("{VehicleId}/requests/summary")]
        public async Task<ActionResult<decimal>> GetRate(Guid VehicleId)
        {
            return Ok(await _mediator.Send(new GetVehicleRequestTotalQuery(VehicleId)));
        }
        [AllowAnonymous]
        [HttpGet("/api/Master/GetOrigins")]
        public async Task<IActionResult> GetExternalOrigins()
        {
            var origins = await _mediator.Send(new GetAllOriginsQuery());
            return Ok(origins);
        }

        [AllowAnonymous]
        [HttpGet("/api/Master/GetStatuses")]
        public async Task<IActionResult> GetExternalStatuses()
        {
            var statuses = await _mediator.Send(new GetAllStatusVehiclesQuery());
            return Ok(statuses);
        }

        [AllowAnonymous]
        [HttpGet("/api/Master/GetConditions")]
        public async Task<IActionResult> GetExternalConditions()
        {
            var conditions = await _mediator.Send(new GetAllConditionsQuery());
            return Ok(conditions);
        }

        [HttpGet("GetLondonVehicleByPlate/{licensePlate}")]
        public async Task<ActionResult> GetLondonVehicleByPlate(string licensePlate, CancellationToken cancellationToken)
        {
            return Ok(await _londonService.GetVehicleByPlateAsync(licensePlate, cancellationToken));
        }

        [HttpGet("GetLondonVehicleAuditLogs/{licensePlate}")]
        public async Task<ActionResult> GetLondonVehicleAuditLogs(string licensePlate, [FromQuery] int pageIndex, [FromQuery] int pageSize, CancellationToken cancellationToken)
        {
            return Ok(await _londonService.GetVehicleAuditLogsAsync(
                licensePlate,
                pageIndex > 0 ? pageIndex : 1,
                pageSize > 0 ? pageSize : 10,
                cancellationToken));
        }

        [AllowAnonymous]
        [HttpGet("/api/Master/GetTypeFuels")]
        public async Task<IActionResult> GetExternalTypeFuels()
        {
            var typeFuels = await _mediator.Send(new GetAllTypeFuelsQuery());
            return Ok(typeFuels);
        }
    }
}