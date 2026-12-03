using Finanzauto.Plaza.Application.Features.Images.Commands.DeleteImage;
using Finanzauto.Plaza.Application.Features.Images.Commands.UploadImages;
using Finanzauto.Plaza.Application.Features.Images.Queries.GetImagesByVehicleId;
using Finanzauto.Plaza.Application.Features.Shared.VMs;
using Finanzauto.Plaza.Application.Features.Surveys.Commands.CreateSurveyClient;
using Finanzauto.Plaza.Application.Features.Surveys.Queries.GetAllSurveysQuery;
using Finanzauto.Plaza.Application.Features.Surveys.Queries.GetSurveyStatus;
using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace Finanzauto.Plaza.API.Controllers
{
    [Authorize]
    [ApiController]
    [Route("api/[Controller]")]
    public class SurveyController : Controller
    {
        private readonly IMediator _mediator;

        public SurveyController(IMediator mediator)
        {
            _mediator = mediator;
        }

        [AllowAnonymous]
        [HttpGet]
        public async Task<ActionResult<SurveyVM>> Get()
        {
            var surveys = await _mediator.Send(new GetAllSurveysQuery());
            return Ok(surveys);
        }

        [AllowAnonymous]
        [HttpPost("CreateSurveyClient")]
        public async Task<ActionResult<SurveyClientVM>> CreateSurveyClient([FromBody] CreateSurveyClientCommand request)
        {
            var surveys = await _mediator.Send(request);
            return Ok(surveys);
        }

        [AllowAnonymous]
        [HttpGet("check-status")]
        public async Task<ActionResult<SurveyStatusVm>> GetSurveyStatus([FromQuery] GetSurveyStatusQuery query)
        {
            var surveys = await _mediator.Send(query);
            return Ok(surveys);
        }
    }
}
