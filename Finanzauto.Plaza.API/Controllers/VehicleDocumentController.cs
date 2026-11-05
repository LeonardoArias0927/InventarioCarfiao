using Finanzauto.Plaza.Application.Features.Shared.Queries;
using Finanzauto.Plaza.Application.Features.Shared.VMs;
using Finanzauto.Plaza.Application.Features.VehicleDocuments.Commands.DeleteVehicleDocument;
using Finanzauto.Plaza.Application.Features.VehicleDocuments.Commands.UploadVehicleDocument;
using Finanzauto.Plaza.Application.Features.VehicleDocuments.Queries.GetUnifiedVehicleDocuments;
using Finanzauto.Plaza.Application.Features.VehicleDocuments.Queries.GetVehicleDocumentFile;
using Finanzauto.Plaza.Application.Features.VehicleDocuments.Queries.GetVehicleDocuments;
using Finanzauto.Plaza.Application.Features.VehicleDocuments.Queries.GetVehicleDocumentUrl;

using MediatR;

using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace Finanzauto.Plaza.API.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    [Authorize]
    public class VehicleDocumentController : ControllerBase
    {
        private readonly IMediator _mediator;

        public VehicleDocumentController(IMediator mediator)
        {
            _mediator = mediator;
        }

        [HttpGet("{vehicleId}")]
        public async Task<ActionResult<List<VehicleDocumentVm>>> GetVehicleDocuments(Guid vehicleId, CancellationToken cancellationToken)
        {
            return Ok(await _mediator.Send(new GetVehicleDocumentsQuery { VehicleId = vehicleId }, cancellationToken));
        }

        [HttpGet("{vehicleId}/all")]
        public async Task<ActionResult<PaginationVM<UnifiedVehicleDocumentVm>>> GetUnifiedVehicleDocuments(Guid vehicleId, [FromQuery] GetUnifiedVehicleDocumentsQuery query, CancellationToken cancellationToken)
        {
            query.VehicleId = vehicleId;
            return Ok(await _mediator.Send(query, cancellationToken));
        }

        [HttpGet("{id}/download")]
        public async Task<ActionResult> DownloadDocument(int id, CancellationToken cancellationToken)
        {
            var (file, mimeType, fileName) = await _mediator.Send(new GetVehicleDocumentFileQuery { Id = id }, cancellationToken);
            return File(file, mimeType, fileName);
        }

        [HttpGet("{id}/url")]
        public async Task<ActionResult<string>> GetDocumentUrl(int id, [FromQuery] int expiryInSeconds, CancellationToken cancellationToken)
        {
            var url = await _mediator.Send(new GetVehicleDocumentUrlQuery
            {
                Id = id,
                ExpiryInSeconds = expiryInSeconds > 0 ? expiryInSeconds : 3600
            }, cancellationToken);

            return Ok(new { url });
        }

        [HttpPost("upload")]
        public async Task<ActionResult<VehicleDocumentVm>> UploadDocument([FromForm] UploadVehicleDocumentCommand command, CancellationToken cancellationToken)
        {
            return Ok(await _mediator.Send(command, cancellationToken));
        }

        [HttpDelete("{id}")]
        public async Task<ActionResult> DeleteDocument(int id, CancellationToken cancellationToken)
        {
            await _mediator.Send(new DeleteVehicleDocumentCommand(id), cancellationToken);
            return Ok();
        }
    }
}
