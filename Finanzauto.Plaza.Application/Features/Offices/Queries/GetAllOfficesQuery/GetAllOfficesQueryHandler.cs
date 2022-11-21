using AutoMapper;
using Finanzauto.Plaza.Application.Contracts.Persistence;
using Finanzauto.Plaza.Application.Exceptions;
using Finanzauto.Plaza.Application.Features.Origins.Queries.GetAllOriginsQuery;
using Finanzauto.Plaza.Application.Features.Shared.VMs;
using Finanzauto.Plaza.Domain;
using MediatR;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Finanzauto.Plaza.Application.Features.Offices.Queries.GetAllOfficesQuery
{
    public class GetAllOfficesQueryHandler : IRequestHandler<GetAllOfficesQuery, List<OfficeVM>>
    {
        private readonly IUnitOfWork _unitOfWork;
        private readonly IMapper _mapper;

        public GetAllOfficesQueryHandler(IUnitOfWork unitOfWork, IMapper mapper)
        {
            _unitOfWork = unitOfWork;
            _mapper = mapper;
        }

        public async Task<List<OfficeVM>> Handle(GetAllOfficesQuery request, CancellationToken cancellationToken)
        {
            var offices = await _unitOfWork.Repository<Office>().GetAllAsync();
            if (!offices.Any()) throw new NotFoundException("No hay oficinas registradas");
            var officesVM = _mapper.Map<List<OfficeVM>>(offices);


            return officesVM;
        }
    }
}
