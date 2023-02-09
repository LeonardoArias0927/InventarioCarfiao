using Finanzauto.Plaza.Application.Features.Requests.Command.CreateRequest;
using Finanzauto.Plaza.Application.Features.Requests.Command.UpdateRequest;
using Finanzauto.Plaza.Application.Features.Requests.Queries.GetRequestsByFilters;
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
        public async Task<ActionResult<string>> CreateRequest([FromBody] CreateRequestCommand command)
        {
#if !DEBUG
        command.RoleId = "2AFAAFDE-163C-4380-9705-507EEE6E66CA";
#endif
            command.RoleId = command.RoleId == null? HttpContext.Items["Role"].ToString() : command.RoleId;
            return await _mediator.Send(command);
        }

        [HttpPost("UpdateRequest")]
        public async Task<ActionResult<string>> UpdateRequest([FromBody] UpdateRequestCommand command)
        {
#if !DEBUG
        command.RoleId = "2AFAAFDE-163C-4380-9705-507EEE6E66CA";
#endif
            command.RoleId = command.RoleId == null ? HttpContext.Items["Role"].ToString() : command.RoleId;
            return await _mediator.Send(command);
        }

        [HttpGet("GetRequestsByFilters")]
        public async Task<ActionResult<PaginationVM<RequestVM>>> GetRequestsByFilters([FromQuery] GetRequestsByFiltersQuery command)
        {
            command.RoleId = command.RoleId == null ? HttpContext.Items["Role"].ToString() : command.RoleId;
            return await _mediator.Send(command);
        }

        [HttpGet("GetUserTypeRequests")]
        public async Task<ActionResult<List<UserTypeRequestVM>>> GetUserTypeRequests([FromQuery] GetUserTypeRequestsQuery command)
        {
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
    }
}
