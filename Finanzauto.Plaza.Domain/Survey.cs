using Finanzauto.Plaza.Domain.Common;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Finanzauto.Plaza.Domain
{
    public class Survey : BaseDomainModel
    {
        public string? QuestionText { get; set; }
        public bool Active { get; set; }
        public string? score1 { get; set; }
        public string? score2 { get; set; }
    }
}
