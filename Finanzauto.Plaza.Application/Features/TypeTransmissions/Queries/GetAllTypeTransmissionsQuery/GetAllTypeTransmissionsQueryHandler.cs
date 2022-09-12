using AutoMapper;
using Finanzauto.Plaza.Application.Contracts.Persistence;
using Finanzauto.Plaza.Application.Exceptions;
using Finanzauto.Plaza.Application.Features.Shared.VMs;
using Finanzauto.Plaza.Domain;
using MediatR;


namespace Finanzauto.Plaza.Application.Features.TypeTransmissions.Queries.GetAllTypeTransmissionsQuery
{
    public class GetAllTypeTransmissionsQueryHandler : IRequestHandler<GetAllTypeTransmissionsQuery, List<TypeTransmissionVM>>
    {
        private readonly IUnitOfWork _unitOfWork;
        private readonly IMapper _mapper;

        public GetAllTypeTransmissionsQueryHandler(IUnitOfWork unitOfWork, IMapper mapper)
        {
            _unitOfWork = unitOfWork;
            _mapper = mapper;
        }

        public async Task<List<TypeTransmissionVM>> Handle(GetAllTypeTransmissionsQuery request, CancellationToken cancellationToken)
        {
            var typeTransmission = await _unitOfWork.Repository<TypeTransmission>().GetAllAsync();
            if (!typeTransmission.Any()) throw new NotFoundException("No hay tipos de transmisión registradas");
            var typeTransmissionVMs = _mapper.Map<List<TypeTransmissionVM>>(typeTransmission);

            return typeTransmissionVMs;
        }
    }
}
