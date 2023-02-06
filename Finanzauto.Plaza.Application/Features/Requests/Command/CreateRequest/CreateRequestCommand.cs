using Finanzauto.Plaza.Application.Features.Shared.VMs;
using MediatR;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Finanzauto.Plaza.Application.Features.Requests.Command.CreateRequest
{
    public class CreateRequestCommand : IRequest<string>
    {
        public Guid VehicleId { get; set; }
        public int StatusVehicleId { get; set; }
        public int StatusRequestId { get; set; }
        public DateTime? ScheduledDate { get; set; }
        public string? ScheduledDescription { get; set; }
        public int? TypeRequestId { get; set; }
        public string? ProviderId { get; set; }
        public string? Location { get; set; }
        public int? TypeVisitId { get; set; }
        public decimal? IVA { get; set; }
        public decimal? Subtotal { get; set; }
        public decimal? Total { get; set; }
        public string? RoleId { get; set; }
        public List<DetailRequestVM>? DetailRequests { get; set; }
    }
}
