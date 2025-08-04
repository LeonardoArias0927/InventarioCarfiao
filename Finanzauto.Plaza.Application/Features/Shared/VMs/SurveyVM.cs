using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Finanzauto.Plaza.Application.Features.Shared.VMs
{
    public class SurveyVM
    {
        public int Id { get; set; }
        public string? QuestionText { get; set; }
        public bool Active { get; set; }
        public string? score1 { get; set; }
        public string? score2 { get; set; }

    }
}
