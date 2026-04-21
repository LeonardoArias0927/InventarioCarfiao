using Finanzauto.Plaza.API.Helpers;
using Finanzauto.Plaza.Application.Commons.Utilities;
using Finanzauto.Plaza.Application.Contracts.Persistence;
using Finanzauto.Plaza.Application.Features.Shared.VMs;
using Finanzauto.Plaza.Domain;
using MediatR;

namespace Finanzauto.Plaza.Application.Features.Surveys.Queries.GetSurveyStatus
{
    public class GetSurveyStatusQueryHandler : IRequestHandler<GetSurveyStatusQuery, SurveyStatusVm>
    {
        private readonly IUnitOfWork _unitOfWork;

        public GetSurveyStatusQueryHandler(IUnitOfWork unitOfWork)
        {
            _unitOfWork = unitOfWork;
        }

        public async Task<SurveyStatusVm> Handle(GetSurveyStatusQuery request, CancellationToken cancellationToken)
        {
            (string? decodedCreditNumber, string? decodedLicensePlate) = SurveyRequestExtension.Decode(request.CreditNumber, request.LicensePlate);

            if (!SurveyRequestExtension.IsCase(decodedLicensePlate))
                return new SurveyStatusVm
                {
                    HasCompleted = false,
                    Message = "El cliente aún no responde la encuesta"
                };

            var surveyClient = await _unitOfWork.Repository<SurveyClient>().GetAsync(sc => sc.CreditNumber.Equals(decodedCreditNumber) && sc.LicensePlate.Equals(decodedLicensePlate));
            var hasCompleted = surveyClient != null && surveyClient.Any();
            return new SurveyStatusVm
            {
                HasCompleted = hasCompleted,
                Message = hasCompleted ?
                    "Ya hemos recibido tus respuestas para esta encuesta" : 
                    "El cliente aún no responde la encuesta"
            };
        }
    }
}
