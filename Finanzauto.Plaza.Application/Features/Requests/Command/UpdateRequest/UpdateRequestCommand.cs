using Finanzauto.Plaza.Application.Features.Shared.VMs;
using MediatR;

namespace Finanzauto.Plaza.Application.Features.Requests.Command.UpdateRequest
{
    public class UpdateRequestCommand : IRequest<string>
    {
        public int Id { get; set; }
        public Guid VehicleId { get; set; }
        public DateTime? DateRequest { get; set; }
        public int? StatusVehicleId { get; set; }
        public DateTime? ScheduledDate { get; set; }
        public int? TypeRequestId { get; set; }
        public Guid? ProviderId { get; set; }
        public string? Location { get; set; }
        public int? TypeVisitId { get; set; }
        public List<DetailRequestVM>? DetailRequests { get; set; }
    }
}
