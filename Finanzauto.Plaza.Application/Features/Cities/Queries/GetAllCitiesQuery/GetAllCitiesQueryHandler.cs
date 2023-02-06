using AutoMapper;
using Finanzauto.Plaza.Application.Contracts.Persistence;
using Finanzauto.Plaza.Application.Exceptions;
using Finanzauto.Plaza.Application.Features.Classes.Queries.GetAllClassesQuery;
using Finanzauto.Plaza.Application.Features.Shared.VMs;
using Finanzauto.Plaza.Domain;
using MediatR;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Finanzauto.Plaza.Application.Features.Cities.Queries.GetAllCitiesQuery
{
    public  class GetAllCitiesQueryHandler : IRequestHandler<GetAllCitiesQuery, List<CityVM>>
    {
        private readonly IUnitOfWork _unitOfWork;
        private readonly IMapper _mapper;

        public GetAllCitiesQueryHandler(IUnitOfWork unitOfWork, IMapper mapper)
        {
            _unitOfWork = unitOfWork;
            _mapper = mapper;
        }

        public async Task<List<CityVM>> Handle(GetAllCitiesQuery request, CancellationToken cancellationToken)
        {
            var cities = await _unitOfWork.Repository<City>().GetAllAsync();
            if (!cities.Any()) throw new NotFoundException("No hay ciudades registradas");
            var citiesVM = _mapper.Map<List<CityVM>>(cities);
            return citiesVM;
        }
    }
}
