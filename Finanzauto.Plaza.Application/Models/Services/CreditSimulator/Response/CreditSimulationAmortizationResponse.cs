using System.Globalization;
using System.Xml.Serialization;

namespace Finanzauto.Plaza.Application.Models.Services.CreditSimulator.Response
{
    public class CreditSimulationAmortizationResponse
    {
        [XmlElement("NumeroCuota")]
        public int QuotaNumber { get; set; }

        [XmlElement("ValorCuotaTotal")]
        public string? QuotaTotalValue { get; set; }

        [XmlElement("ValorCuotaSeguro")]
        public string? QuotaInsuranceValue { get; set; }

        [XmlElement("ValorGPS")]
        public string? GpsValue { get; set; }

        [XmlElement("ValorAsistenciaAsisya")]
        public string? AsisyaAssistanceValue { get; set; }

        [XmlElement("ValorSeguroDesempleo")]
        public string? UnemploymentInsuranceValue { get; set; }

        [XmlElement("ValorSeguroCancer")]
        public string? CancerInsuranceValue { get; set; }

        [XmlElement("ValorCuota")]
        public string? QuotaValue { get; set; }

        [XmlElement("ValorCapital")]
        public string? CapitalValue { get; set; }

        [XmlElement("ValorIntereses")]
        public string? InterestValue { get; set; }

        [XmlElement("ValorSaldo")]
        public string? RemainderValue { get; set; }

        [XmlElement("CuotaExtra")]
        public string? ExtraQuota { get; set; }

        [XmlIgnore]
        public DateOnly? Date { get; set; }

        [XmlElement("Fecha")]
        public string? DateXml
        {
            get => Date?.ToString("dd/MM/yyyy", CultureInfo.InvariantCulture);
            set => Date = string.IsNullOrWhiteSpace(value) ? default : Date = DateOnly.ParseExact(value, "dd/MM/yyyy", CultureInfo.InvariantCulture);
        }
    }
}
