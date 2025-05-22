using System.Xml.Serialization;

namespace Finanzauto.Plaza.Application.Models.Services.CreditSimulator.Response
{
    public class CreditSimulationResumeResponse
    {
        [XmlElement("ValorDeudaTotal")]
        public string TotalDebt { get; set; }

        [XmlElement("ValorTotalIntereses")]
        public string TotalInterest { get; set; }

        [XmlElement("ValorSegurosVida")]
        public string LifeInsuranceValue{ get; set; }

        [XmlElement("ValorSegurosMetLife")]
        public string MetLifeInsuranceValue { get; set; }

        [XmlElement("ValorAsistenciaTotal")]
        public string TotalAssistanceValue { get; set; }

        [XmlElement("ValorSeguroDesempleoTotal")]
        public string TotalUnemploymentInsuranceValue { get; set; }

        [XmlElement("ValorSeguroCancerTotal")]
        public string TotalCancerInsuranceValue { get; set; }

        [XmlElement("ValorSegurosVehiculos")]
        public string VehicleInsuranceValue { get; set; }

        [XmlElement("ValorAFinanciar")]
        public string FinancialValue { get; set; }

        [XmlElement("ValorBaseSeguroVida")]
        public string LifeBaseInsuranseValue{ get; set; }
    }
}
