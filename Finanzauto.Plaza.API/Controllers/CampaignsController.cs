using Finanzauto.Plaza.Application.Exceptions;
using Finanzauto.Plaza.Application.Features.Campaigns.Commands.AddCampaignResponse;
using Finanzauto.Plaza.Application.Features.Campaigns.Queries.GetCampaignBySlug;
using Finanzauto.Plaza.Application.Features.Configurations.Queries.GetConfigurationByKey;
using MediatR;
using Microsoft.AspNetCore.Mvc;
using System.Net;

namespace Finanzauto.Plaza.API.Controllers
{
    [ApiController]
    [Route("api/[Controller]")]
    public class CampaignsController : ControllerBase
    {
        private readonly IMediator _mediator;
        private readonly string _apiKey;

        public CampaignsController(IMediator mediator)
        {
            _mediator = mediator;
            _apiKey = _mediator.Send(new GetConfigurationByKeyQuery("ApiKey")).Result.Value;
        }

        [HttpPost("{campaignId}/responses")]
        [ProducesResponseType(typeof(int), (int)HttpStatusCode.OK)]
        public async Task<ActionResult> SaveCampaignResponse(int campaignId, [FromHeader] string apiKey, [FromBody] AddCampaignResponseCommand cmd)
        {
            if (_apiKey != apiKey)
                throw new BadRequestException("apikey no valida.");
            cmd.CampaignId = campaignId;
            return Ok(await _mediator.Send(cmd));
        }

        [HttpGet("{campaignSlug}")]
        [ProducesResponseType(typeof(int), (int)HttpStatusCode.OK)]
        public async Task<ActionResult> GetCampaignBySlug(string campaignSlug, [FromHeader] string apiKey)
        {
            if (_apiKey != apiKey)
                throw new BadRequestException("apikey no valida.");
            return Ok(await _mediator.Send(new GetCampaignBySlugQuery(campaignSlug)));
        }
    }
}
