namespace Finanzauto.Plaza.Application.Features.Shared.VMs
{
    /// <summary>
    /// Documento de vehículo unificado entre los orígenes MinIO/Alfresco (Plaza) y London.
    /// </summary>
    public class UnifiedVehicleDocumentVm
    {
        /// <summary>Id del registro en P.VehicleDocuments. 0 cuando proviene de London.</summary>
        public int Id { get; set; }
        public Guid VehicleId { get; set; }
        public string? FileName { get; set; }
        public string? ContentType { get; set; }
        /// <summary>Contenido del archivo (base64) cuando el origen lo entrega; vacío para MinIO.</summary>
        public string? Content { get; set; }
        public DateTime? CreatedDate { get; set; }
        /// <summary>Concepto/tipo del documento (P.VehicleDocuments.Concept o el campo equivalente en London).</summary>
        public string? Concept { get; set; }
        /// <summary>"Inventario/Equirent" (MinIO) o "London".</summary>
        public string Source { get; set; } = string.Empty;
        /// <summary>Dónde está el archivo: "MinIO", "Alfresco" o "London". Indica qué endpoints usar para descargarlo.</summary>
        public string Storage { get; set; } = string.Empty;
    }
}
