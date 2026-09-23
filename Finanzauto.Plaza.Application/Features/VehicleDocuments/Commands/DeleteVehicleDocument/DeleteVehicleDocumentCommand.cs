using MediatR;

namespace Finanzauto.Plaza.Application.Features.VehicleDocuments.Commands.DeleteVehicleDocument
{
    public class DeleteVehicleDocumentCommand : IRequest
    {
        public int Id { get; set; }

        public DeleteVehicleDocumentCommand(int id)
        {
            Id = id;
        }
    }
}
