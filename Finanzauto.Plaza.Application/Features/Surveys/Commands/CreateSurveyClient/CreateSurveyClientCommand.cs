using Finanzauto.Plaza.Application.Features.Shared.VMs;
using Finanzauto.Plaza.Domain;
using MediatR;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Finanzauto.Plaza.Application.Features.Surveys.Commands.CreateSurveyClient
{
    public class CreateSurveyClientCommand : IRequest<List<SurveyClient>>
    {
        public string? CreditNumber { get; set; }
        public string LicensePlate { get; set; }
        public List<SurveyClientVM> Questions { get; set; }
    }
}
