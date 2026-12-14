using Finanzauto.Plaza.Domain.Common;

namespace Finanzauto.Plaza.Domain
{
    public class VehicleDocument : BaseDomainModel
    {
        public Guid VehicleId { get; set; }
        public string ObjectKey { get; set; }
        public string FileName { get; set; }
        public string? OriginalName { get; set; }
        public string? ContentType { get; set; }
        public long? Size { get; set; }
        public string? Concept { get; set; }
        /// <summary>Nodo de Alfresco. Si tiene valor, el archivo está en Alfresco; si no, en MinIO.</summary>
        public Guid? NodeId { get; set; }

        public virtual Vehicle? Vehicle { get; set; }
    }
}
