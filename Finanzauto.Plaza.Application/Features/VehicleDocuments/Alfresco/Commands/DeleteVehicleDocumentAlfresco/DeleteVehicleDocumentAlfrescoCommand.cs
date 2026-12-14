using MediatR;

namespace Finanzauto.Plaza.Application.Features.VehicleDocuments.Alfresco.Commands.DeleteVehicleDocumentAlfresco
{
    public class DeleteVehicleDocumentAlfrescoCommand : IRequest
    {
        public int Id { get; set; }

        public DeleteVehicleDocumentAlfrescoCommand(int id)
        {
            Id = id;
        }
    }
}
