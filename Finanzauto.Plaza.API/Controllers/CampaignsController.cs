using Finanzauto.Plaza.API.Filters;
using Finanzauto.Plaza.Application.Exceptions;
using Finanzauto.Plaza.Application.Features.Campaigns.Commands.AddCampaignResponse;
using Finanzauto.Plaza.Application.Features.Campaigns.Queries.GetCampaignBySlug;
using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System.Net;

namespace Finanzauto.Plaza.API.Controllers
{
    [AllowAnonymous] // público: sin JWT, cada acción exige [ApiKey]
    [ApiController]
    [Route("api/[Controller]")]
    public class CampaignsController : ControllerBase
    {
        private readonly IMediator _mediator;

        public CampaignsController(IMediator mediator)
        {
            _mediator = mediator;
        }

        [HttpPost("{campaignId}/responses")]
        [ProducesResponseType(typeof(int), (int)HttpStatusCode.OK)]
        [ApiKey]
        public async Task<ActionResult> SaveCampaignResponse(int campaignId, [FromBody] AddCampaignResponseCommand cmd)
        {
            cmd.CampaignId = campaignId;
            return Ok(await _mediator.Send(cmd));
        }

        [HttpGet("{campaignSlug}")]
        [ProducesResponseType(typeof(int), (int)HttpStatusCode.OK)]
        [ApiKey]
        public async Task<ActionResult> GetCampaignBySlug(string campaignSlug)
        {
            return Ok(await _mediator.Send(new GetCampaignBySlugQuery(campaignSlug)));
        }
    }
}
