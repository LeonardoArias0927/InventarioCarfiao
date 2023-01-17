using Finanzauto.Plaza.Domain;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Finanzauto.Plaza.Application.Features.Shared.VMs
{
    public class RequestVM
    {
        public int Id { get; set; }
        public Guid VehicleId { get; set; }
        public string? LicencePlate { get; set; }
        public string? Brand { get; set; }
        public int StatusVehicleId { get; set; }
        public string? Status { get; set; }
        public int StatusRequestId { get; set; }
        public string? StatusRequest { get; set; }
        public DateTime? ScheduledDate { get; set; }
        public int TypeRequestId { get; set; }
        public string? TypeRequest { get; set; }
        public string ProviderId { get; set; }
        public string? Provider { get; set; }
        public string? Location { get; set; }
        public int? TypeVisitId { get; set; }
        public string? TypeVisit { get; set; }
        public decimal? IVA { get; set; }
        public decimal? Subtotal { get; set; }
        public decimal? Total { get; set; }
        public DateTime? CreatedDate { get; set; }
        public List<DetailRequestVM>? DetailRequests { get; set; }
    }
}
