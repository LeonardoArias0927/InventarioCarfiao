using Finanzauto.Plaza.Application.Features.Shared.VMs;
using MediatR;

namespace Finanzauto.Plaza.Application.Features.Surveys.Queries.GetSurveyStatus
{
    public class GetSurveyStatusQuery : IRequest<SurveyStatusVm>
    {
        public string? CreditNumber { get; set; }
        public string LicensePlate { get; set; }
    }
}
