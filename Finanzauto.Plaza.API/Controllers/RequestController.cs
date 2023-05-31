using Finanzauto.Plaza.Application.Features.Requests.Command.CreateRequest;
using Finanzauto.Plaza.Application.Features.Requests.Command.UpdateRequest;
using Finanzauto.Plaza.Application.Features.Requests.Queries.GetRequestsByFilters;
using Finanzauto.Plaza.Application.Features.Requests.Queries.GetStatusRequestGPS;
using Finanzauto.Plaza.Application.Features.Shared.Queries;
using Finanzauto.Plaza.Application.Features.Shared.VMs;
using Finanzauto.Plaza.Application.Features.Taxes.Queries.GetAllTaxesQuery;
using Finanzauto.Plaza.Application.Features.TypeRequests.Queries.GetAllTypeRequestsQuery;
using Finanzauto.Plaza.Application.Features.TypeRequests.Queries.GetUserTypeRequestsQuery;
using Finanzauto.Plaza.Application.Features.TypeVisits.Queries.GetAllTypeVisitsQuery;
using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using System.Configuration;
using System.Net.Http;
using static Microsoft.EntityFrameworkCore.DbLoggerCategory.Database;

namespace Finanzauto.Plaza.API.Controllers
{
#if !DEBUG
        [Authorize]
#endif
    [ApiController]
    [Route("api/[Controller]")]
    public class RequestController : Controller
    {
        private readonly IMediator _mediator;
        public RequestController(IMediator mediator)
        {
            _mediator = mediator;
        }

        [HttpPost("CreateRequest")]
        public async Task<ActionResult<RequestDetailVM>> CreateRequest([FromBody] CreateRequestCommand command)
        {
            command.UserSenderId = HttpContext.Items["User"].ToString();
            return await _mediator.Send(command);
        }

        [HttpPost("UpdateRequest")]
        public async Task<ActionResult<string>> UpdateRequest([FromBody] UpdateRequestCommand command)
        {
            command.UserSenderId = HttpContext.Items["User"].ToString();
            return await _mediator.Send(command);
        }

        [HttpGet("GetRequestsByFilters")]
        public async Task<ActionResult<PaginationVM<RequestVM>>> GetRequestsByFilters([FromQuery] GetRequestsByFiltersQuery command)
        {
            command.UserSenderId = HttpContext.Items["User"].ToString();
            return await _mediator.Send(command);
        }

        [HttpGet("GetUserTypeRequests")]
        public async Task<ActionResult<List<UserTypeRequestVM>>> GetUserTypeRequests([FromQuery] GetUserTypeRequestsQuery command)
        {

            if (command.TypeRequestId == null)
            command.UserId = command.UserId ?? HttpContext.Items["User"].ToString();
           
            return await _mediator.Send(command);
        }

        [HttpGet("GetTypeRequests")]
        public async Task<ActionResult<List<TypeRequestVM>>> GetTypeRequests()
        {
            var typeRequests = await _mediator.Send(new GetAllTypeRequestsQuery());
            return Ok(typeRequests);
        }

        [HttpGet("GetTypeVisits")]
        public async Task<ActionResult<List<TypeVisitVM>>> GetTypeVisits()
        {
            var typeVisits = await _mediator.Send(new GetAllTypeVisitsQuery());
            return Ok(typeVisits);
        }

        [HttpGet("GetTaxes")]
        public async Task<ActionResult<List<TaxVM>>> GetTaxes([FromQuery] bool? AddByDefault)
        {
            var taxes = await _mediator.Send(new GetAllTaxesQuery(AddByDefault));
            return Ok(taxes);
        }

        [HttpGet("GetStatusRequestGPS")]
        public async Task<ActionResult<StatusVehicleVM>> GetStatusRequestGPS([FromQuery] GetStatusRequestGPSQuery command)
        {
            return await _mediator.Send(command);
        }

    }
}
