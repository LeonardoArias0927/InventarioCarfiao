namespace Finanzauto.Plaza.Application.Models.Services.CreditSimulator
{
    public class CreditSimulatorSettings
    {
        public string BaseUrl { get; set; }
        public string Key { get; set; }
        public string RatesKey { get; set; }
        public string Category { get; set; }
        public int PlanId { get; set; }
        public int BaseLifeInsuranceiIndex { get; set; }
        public int MetLifeInsuranceQuantity { get; set; }
        public int AsisyaInsuranceQuantity { get; set; }
        public int AsisyaPreferentialQuantity { get; set; }
        public bool AppliesUnemploymentInsurance { get; set; }
        public bool AppliesCanInsurance { get; set; }
        public int LifeInsuranceQuantity { get; set; }
        public int GpsPlusQuantity { get; set; }
        public double GpsPlusValue { get; set; }
        public decimal Iva { get; set; }
        public string MinWage { get; set; }
        public int DefaultTermValue { get; set; }
        public decimal DefaultPercentageInitialFee { get; set; }
    }
}
