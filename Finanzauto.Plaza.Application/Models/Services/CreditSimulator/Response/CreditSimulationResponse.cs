using System.Xml.Serialization;

namespace Finanzauto.Plaza.Application.Models.Services.CreditSimulator.Response
{
    [XmlRoot("TblAmortizacion")]
    public class CreditSimulationResponse
    {
        [XmlElement("codigoMensaje")]
        public int MessageCode { get; set; }

        [XmlElement("descMensaje")]
        public string MessageDescription { get; set; }

        [XmlElement("TotalesAmortizar")]
        public CreditSimulationResumeResponse Resume { get; set; }

        [XmlArray("TblAmortizar")]
        [XmlArrayItem("PlanAmortizacion")]
        public List<CreditSimulationAmortizationResponse> Amortizations { get; set; }
    }
}
