using Finanzauto.Plaza.Domain.Common;
using System.ComponentModel.DataAnnotations;

namespace Finanzauto.Plaza.Domain
{
    public class PercentInsuranceVehicle : BaseDomainModel
    {

        public string CodeFasecolda { get; set; }
        public decimal Value { get; set; }
        public decimal? AverageRate { get; set; }
    }
}
