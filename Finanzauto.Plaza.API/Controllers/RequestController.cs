using Finanzauto.Plaza.Application.Features.Configurations.Queries.GetConfigurationByKey;
using Finanzauto.Plaza.Application.Features.Requests.Command.CreateRequest;
using Finanzauto.Plaza.Application.Features.Requests.Command.UpdateRequest;
using Finanzauto.Plaza.Application.Features.Requests.Queries.GetRequestsByFilters;
using Finanzauto.Plaza.Application.Features.Shared.Queries;
using Finanzauto.Plaza.Application.Features.Shared.VMs;
using Finanzauto.Plaza.Application.Features.StatusVehicles.GetAllStatusVehiclesQuery;
using Finanzauto.Plaza.Application.Features.TypeRequests.Queries.GetAllTypeRequestsQuery;
using Finanzauto.Plaza.Application.Features.TypeVisits.Queries.GetAllTypeVisitsQuery;
using Finanzauto.Plaza.Domain;
using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace Finanzauto.Plaza.API.Controllers
{
#if !DEBUG
        [Authorize(Roles = "Administrator,Operator")]
#endif
    public class RequestController : Controller
    {
        private readonly IMediator _mediator;

        public RequestController(IMediator mediator)
        {
            _mediator = mediator;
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

        [HttpGet("GetRequestsByFilters")]
        public async Task<ActionResult<PaginationVM<RequestVM>>> GetRequestsByFilters([FromQuery] GetRequestsByFiltersQuery command)
        {
            return await _mediator.Send(command);
        }

        [HttpPost("CreateRequest")]
        public async Task<ActionResult<string>> CreateRequest([FromBody] CreateRequestCommand command)
        {
            return await _mediator.Send(command);
        }

        [HttpPost("UpdateRequest")]
        public async Task<ActionResult<string>> UpdateRequest([FromBody] UpdateRequestCommand command)
        {
            return await _mediator.Send(command);
        }

    }
}
