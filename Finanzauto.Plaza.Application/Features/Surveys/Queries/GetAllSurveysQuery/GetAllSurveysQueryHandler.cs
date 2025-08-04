using AutoMapper;
using Finanzauto.Plaza.Application.Contracts.Persistence;
using Finanzauto.Plaza.Application.Exceptions;
using Finanzauto.Plaza.Application.Features.Shared.VMs;
using Finanzauto.Plaza.Application.Specifications.Images;
using Finanzauto.Plaza.Domain;
using MediatR;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Finanzauto.Plaza.Application.Features.Surveys.Queries.GetAllSurveysQuery
{
    public class GetAllSurveysQueryHandler : IRequestHandler<GetAllSurveysQuery, List<SurveyVM>>
    {
        private readonly IUnitOfWork _unitOfWork;
        private readonly IMapper _mapper;

        public GetAllSurveysQueryHandler(IUnitOfWork unitOfWork, IMapper mapper)
        {
            _unitOfWork = unitOfWork;
            _mapper = mapper;
        }

        public async Task<List<SurveyVM>> Handle(GetAllSurveysQuery request, CancellationToken cancellationToken)
        {
            var surveys = await _unitOfWork.Repository<Survey>().GetAllAsync();
            if (!surveys.Any()) throw new NotFoundException("No hay preguntas registradas");
            var surveysVM = _mapper.Map<List<SurveyVM>>(surveys);
            return surveysVM;
        }
    }
}
