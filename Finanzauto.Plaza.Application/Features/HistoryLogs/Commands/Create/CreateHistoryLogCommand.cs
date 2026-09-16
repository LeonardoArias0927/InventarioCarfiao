using MediatR;

namespace Finanzauto.Plaza.Application.Features.HistoryLogs.Commands.Create
{
    public class CreateHistoryLogCommand : IRequest
    {
        public DateTime? Date { get; set; }
        public string? OrderNumber { get; set; }
        public decimal? Value { get; set; }
        public string? Description { get; set; }
        public string? Supplier { get; set; }
        public string? LicensePlate { get; set; }
    }
}
