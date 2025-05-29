using Newtonsoft.Json;

namespace Finanzauto.Plaza.Application.Models.Services.CreditSimulator.Request
{
    public class CreditSimulatorRequest
    {
        [JsonProperty("llave")]
        public string Key { get; set; }

        [JsonProperty("idPlan")]
        public int PlanId { get; set; }

        [JsonProperty("valorVehiculo")]
        public double VehicleValue { get; set; }

        [JsonProperty("valorAFinanciar")]
        public double FinancialValue { get; set; }

        [JsonProperty("plazo")]
        public int Term { get; set; }

        [JsonProperty("tasa")]
        public double Rate { get; set; }

        [JsonProperty("indBaseSeguroVida")]
        public int BaseLifeInsuranceiIndex { get; set; }

        [JsonProperty("cantidadSeguroMetLife")]
        public int MetLifeInsuranceQuantity { get; set; }

        [JsonProperty("cantidadAsisyaBasisco")]
        public int AsisyaInsuranceQuantity { get; set; }

        [JsonProperty("cantidadAsisyaPreferencial")]
        public int AsisyaPreferentialQuantity { get; set; }

        [JsonProperty("aplicaSeguroDesempleo")]
        public bool AppliesUnemploymentInsurance { get; set; }

        [JsonProperty("aplicaSeguroCan")]
        public bool AppliesCanInsurance { get; set; }

        [JsonProperty("VlrSeguroVeh")]
        public double VehicleInsuranceValue { get; set; }

        [JsonProperty("cantidadSegurosVida")]
        public int LifeInsuranceQuantity { get; set; }

        [JsonProperty("valorGPS")]
        public double GPSValue { get; set; }
    }
}
