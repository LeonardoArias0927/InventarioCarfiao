namespace Finanzauto.Plaza.Domain
{
    // Tabla escrita por el sink MSSqlServer de Serilog; no hereda de BaseDomainModel
    public class SystemLog
    {
        public long Id { get; set; }
        public string? Message { get; set; }
        public string? Level { get; set; }
        public DateTime TimeStamp { get; set; }
        public string? Exception { get; set; }
        public string? LogEvent { get; set; }
        public Guid? UserId { get; set; }
        public string? UserName { get; set; }
        public string? RequestMethod { get; set; }
        public string? RequestUrl { get; set; }
        public string? RequestPath { get; set; }
        public int? StatusCode { get; set; }
        public float? Elapsed { get; set; }
        public string? ClientIp { get; set; }
    }
}
