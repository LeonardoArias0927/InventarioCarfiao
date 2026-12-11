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

        private static readonly string[] DateFormats =
        {
            "yyyy-MM-dd",
            "dd/MM/yyyy",
            "MM/dd/yyyy",
            "dd-MM-yyyy",
            "yyyy-MM-ddTHH:mm:ss",
            "dd/MM/yyyy HH:mm:ss"
        };

        [XmlElement("Fecha")]
        public string? DateRaw { get; set; }

        [XmlIgnore]
        public DateOnly? Date
        {
            get
            {
                if (string.IsNullOrWhiteSpace(DateRaw))
                    return null;
                if (DateOnly.TryParseExact(DateRaw.Trim(), DateFormats, CultureInfo.InvariantCulture, DateTimeStyles.None, out var date))
                    return date;
                return DateOnly.TryParse(DateRaw.Trim(), CultureInfo.InvariantCulture, DateTimeStyles.None, out var fallback)
                    ? fallback
                    : null;
            }
        }
    }
}
