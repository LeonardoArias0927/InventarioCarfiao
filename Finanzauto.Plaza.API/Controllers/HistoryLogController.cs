using Finanzauto.Plaza.Application.Features.HistoryLogs.Commands.Create;

using MediatR;

using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace Finanzauto.Plaza.API.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    [Authorize]
    public class HistoryLogController : ControllerBase
    {
        private readonly ISender _sender;

        public HistoryLogController(ISender sender)
        {
            _sender = sender;
        }

        [HttpPost]
        public async Task<ActionResult> CreateHistoryLog([FromBody] CreateHistoryLogCommand command, CancellationToken cancellationToken)
        {
            await _sender.Send(command, cancellationToken);

            return Ok();
        }
    }
}
