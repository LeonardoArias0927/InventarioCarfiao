namespace Finanzauto.Plaza.Application.Features.Shared.VMs
{
    /// <summary>
    /// Registro de histórico de gestión unificado entre el origen local (P.HistoryLogs)
    /// y los audit-logs de la API externa London.
    /// </summary>
    public class UnifiedHistoryLogVm
    {
        /// <summary>Fecha del evento.</summary>
        public DateTime? Date { get; set; }
        /// <summary>Módulo donde se originó el registro (reportado por London; nulo para registros locales).</summary>
        public string? ModuleName { get; set; }
        /// <summary>Nombre de la acción/evento. En London es el campo <c>action</c>; en registros locales se toma de <c>Description</c>.</summary>
        public string? Action { get; set; }
        /// <summary>Acción / descripción del evento.</summary>
        public string? Description { get; set; }
        public string? OrderNumber { get; set; }
        public string? Supplier { get; set; }
        public decimal? Value { get; set; }
        public string? LicensePlate { get; set; }
        public Guid? VehicleId { get; set; }
        /// <summary>"Plaza" (base local) o "London" (API externa).</summary>
        public string Source { get; set; } = string.Empty;
        /// <summary>Fecha de creación del registro (CreatedDate local o su equivalente en London).</summary>
        public DateTime? Created { get; set; }
        /// <summary>Identificador del usuario que realizó la acción (GUID local o id reportado por London).</summary>
        public string? User { get; set; }
        /// <summary>Nombre del usuario que realizó la acción, cuando se puede resolver.</summary>
        public string? UserName { get; set; }
    }
}
