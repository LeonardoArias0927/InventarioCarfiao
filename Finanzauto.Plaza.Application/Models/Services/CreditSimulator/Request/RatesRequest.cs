using Newtonsoft.Json;

namespace Finanzauto.Plaza.Application.Models.Services.CreditSimulator.Request
{
    public class RatesRequest
    {
        [JsonProperty("Llave")]
        public string Key { get; set; }
    }
}
