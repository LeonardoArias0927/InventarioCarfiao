using Finanzauto.Plaza.Application.Features.Shared.VMs;
using Finanzauto.Plaza.Application.Features.VehicleDocuments.Alfresco.Commands.DeleteVehicleDocumentAlfresco;
using Finanzauto.Plaza.Application.Features.VehicleDocuments.Alfresco.Commands.UploadVehicleDocumentAlfresco;
using Finanzauto.Plaza.Application.Features.VehicleDocuments.Alfresco.Queries.GetVehicleDocumentFileAlfresco;
using Finanzauto.Plaza.Application.Features.VehicleDocuments.Alfresco.Queries.GetVehicleDocumentsAlfresco;
using Finanzauto.Plaza.Application.Features.VehicleDocuments.Alfresco.Queries.GetVehicleDocumentUrlAlfresco;

using MediatR;

using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace Finanzauto.Plaza.API.Controllers
{
    /// <summary>
    /// Documentos de vehículos almacenados en Alfresco. Mismo contrato que <see cref="VehicleDocumentController"/> (MinIO).
    /// El listado unificado sigue en api/VehicleDocument/{vehicleId}/all e incluye ambos almacenamientos.
    /// </summary>
    [Route("api/[controller]")]
    [ApiController]
    [Authorize]
    public class VehicleDocumentAlfrescoController : ControllerBase
    {
        private readonly IMediator _mediator;

        public VehicleDocumentAlfrescoController(IMediator mediator)
        {
            _mediator = mediator;
        }

        [HttpGet("{vehicleId}")]
        public async Task<ActionResult<List<VehicleDocumentVm>>> GetVehicleDocuments(Guid vehicleId, CancellationToken cancellationToken)
        {
            return Ok(await _mediator.Send(new GetVehicleDocumentsAlfrescoQuery { VehicleId = vehicleId }, cancellationToken));
        }

        [HttpGet("{id}/download")]
        public async Task<ActionResult> DownloadDocument(int id, CancellationToken cancellationToken)
        {
            var (file, mimeType, fileName) = await _mediator.Send(new GetVehicleDocumentFileAlfrescoQuery { Id = id }, cancellationToken);
            return File(file, mimeType, fileName);
        }

        [HttpGet("{id}/url")]
        public async Task<ActionResult<string>> GetDocumentUrl(int id, [FromQuery] int expiryInSeconds, CancellationToken cancellationToken)
        {
            var url = await _mediator.Send(new GetVehicleDocumentUrlAlfrescoQuery
            {
                Id = id,
                ExpiryInSeconds = expiryInSeconds > 0 ? expiryInSeconds : 3600
            }, cancellationToken);

            return Ok(new { url });
        }

        [HttpPost("upload")]
        public async Task<ActionResult<VehicleDocumentVm>> UploadDocument([FromForm] UploadVehicleDocumentAlfrescoCommand command, CancellationToken cancellationToken)
        {
            return Ok(await _mediator.Send(command, cancellationToken));
        }

        [HttpDelete("{id}")]
        public async Task<ActionResult> DeleteDocument(int id, CancellationToken cancellationToken)
        {
            await _mediator.Send(new DeleteVehicleDocumentAlfrescoCommand(id), cancellationToken);
            return Ok();
        }
    }
}
