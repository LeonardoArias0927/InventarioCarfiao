using Finanzauto.Plaza.Domain.Common;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Finanzauto.Plaza.Domain
{
    public class SurveyClient : BaseDomainModel
    {
        public Guid SurveyClientId { get; set; }
        public string? CreditNumber { get; set; }
        public int SurveyId { get; set; }
        public Survey? Survey { get; set; }
        public int Rating { get; set; }
        public string LicensePlate { get; set; }
    }
}
