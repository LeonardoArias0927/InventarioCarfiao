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

        public virtual Vehicle? Vehicle { get; set; }
    }
}
