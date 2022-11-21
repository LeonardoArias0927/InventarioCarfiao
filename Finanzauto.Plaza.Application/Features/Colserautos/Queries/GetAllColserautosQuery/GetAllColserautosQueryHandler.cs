using AutoMapper;
using Finanzauto.Plaza.Application.Contracts.Persistence;
using Finanzauto.Plaza.Application.Exceptions;
using Finanzauto.Plaza.Application.Features.Offices.Queries.GetAllOfficesQuery;
using Finanzauto.Plaza.Application.Features.Shared.VMs;
using Finanzauto.Plaza.Domain;
using MediatR;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Finanzauto.Plaza.Application.Features.Colserautos.Queries.GetAllColserautosQuery
{
    public class GetAllColserautosQueryHandler : IRequestHandler<GetAllColserautosQuery, List<ColserautoVM>>
    {
        private readonly IUnitOfWork _unitOfWork;
        private readonly IMapper _mapper;

        public GetAllColserautosQueryHandler(IUnitOfWork unitOfWork, IMapper mapper)
        {
            _unitOfWork = unitOfWork;
            _mapper = mapper;
        }

        public async Task<List<ColserautoVM>> Handle(GetAllColserautosQuery request, CancellationToken cancellationToken)
        {
            var colserautos = await _unitOfWork.Repository<Colserauto>().GetAllAsync();
            if (!colserautos.Any()) throw new NotFoundException("No hay registros");
            var colserautosVM = _mapper.Map<List<ColserautoVM>>(colserautos);
            return colserautosVM;
        }
    }
}
