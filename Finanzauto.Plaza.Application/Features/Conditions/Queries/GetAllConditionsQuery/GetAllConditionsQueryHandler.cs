using AutoMapper;
using Finanzauto.Plaza.Application.Contracts.Persistence;
using Finanzauto.Plaza.Application.Exceptions;
using Finanzauto.Plaza.Application.Features.Shared.VMs;
using Finanzauto.Plaza.Domain;
using MediatR;


namespace Finanzauto.Plaza.Application.Features.Conditions.Queries.GetAllConditionsQuery
{
    public class GetAllConditionsQueryHandler : IRequestHandler<GetAllConditionsQuery, List<ConditionVM>>
    {
        private readonly IUnitOfWork _unitOfWork;
        private readonly IMapper _mapper;

        public GetAllConditionsQueryHandler(IUnitOfWork unitOfWork, IMapper mapper)
        {
            _unitOfWork = unitOfWork;
            _mapper = mapper;
        }

        public async Task<List<ConditionVM>> Handle(GetAllConditionsQuery request, CancellationToken cancellationToken)
        {
            var conditions = await _unitOfWork.Repository<Condition>().GetAllAsync();
            if (!conditions.Any()) throw new NotFoundException("No hay condiciones registradas");
            return _mapper.Map<List<ConditionVM>>(conditions);
        }
    }
}
