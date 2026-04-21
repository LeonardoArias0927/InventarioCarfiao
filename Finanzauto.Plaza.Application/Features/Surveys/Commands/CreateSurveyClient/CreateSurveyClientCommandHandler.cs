using AutoMapper;
using Finanzauto.Plaza.API.Helpers;
using Finanzauto.Plaza.Application.Commons.Utilities;
using Finanzauto.Plaza.Application.Contracts.Persistence;
using Finanzauto.Plaza.Application.Exceptions;
using Finanzauto.Plaza.Application.Features.Shared.VMs;
using Finanzauto.Plaza.Application.Features.Vehicles.Commands.CreateVehicle;
using Finanzauto.Plaza.Domain;
using MediatR;
using Microsoft.Extensions.Logging;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Finanzauto.Plaza.Application.Features.Surveys.Commands.CreateSurveyClient
{
    public class CreateSurveyClientCommandHandler : IRequestHandler<CreateSurveyClientCommand, List<SurveyClient>>
    {
        private readonly IUnitOfWork _unitOfWork;
        private readonly IMapper _mapper;

        public CreateSurveyClientCommandHandler(IUnitOfWork unitOfWork, IMapper mapper)
        {
            _unitOfWork = unitOfWork;
            _mapper = mapper;
        }

        public async Task<List<SurveyClient>> Handle(CreateSurveyClientCommand request, CancellationToken cancellationToken)
        {

            if (request.Questions == null || !request.Questions.Any())
                throw new BadRequestException("No se proporcionaron preguntas.");

            (string? decodedCreditNumber, string? decodedLicensePlate) = SurveyRequestExtension.Decode(request.CreditNumber, request.LicensePlate);

            if (SurveyRequestExtension.IsCase(decodedLicensePlate))
            {
                var surveyClient = await _unitOfWork.Repository<SurveyClient>().GetAsync(sc => sc.CreditNumber.Equals(decodedCreditNumber) && sc.LicensePlate.Equals(decodedLicensePlate));
                if (surveyClient != null && surveyClient.Any())
                    throw new BadRequestException("El cliente ya respondió la encuesta");
            }

            var surveyClients = request.Questions.Select(q => new SurveyClient
            {
                CreditNumber = decodedCreditNumber,
                LicensePlate = decodedLicensePlate,
                SurveyId = q.SurveyId,
                Rating = q.Rating
            }).ToList();

            foreach (var surveyClient in surveyClients)
            {
                await _unitOfWork.Repository<SurveyClient>().AddAsync(surveyClient);
            }
            return surveyClients;
        }
    }


}
