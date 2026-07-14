using AutoMapper;
using Finanzauto.Plaza.Application.Contracts.Persistence;
using Finanzauto.Plaza.Application.Exceptions;
using Finanzauto.Plaza.Application.Features.Shared.VMs;
using Finanzauto.Plaza.Domain;
using MediatR;

namespace Finanzauto.Plaza.Application.Features.Classes.Queries.GetAllClassesQuery
{
    public class GetAllClassesQueryHandler : IRequestHandler<GetAllClassesQuery, List<ClassVM>>
    {
        private readonly IUnitOfWork _unitOfWork;
        private readonly IMapper _mapper;

        public GetAllClassesQueryHandler(IUnitOfWork unitOfWork, IMapper mapper)
        {
            _unitOfWork = unitOfWork;
            _mapper = mapper;
        }

        public async Task<List<ClassVM>> Handle(GetAllClassesQuery request, CancellationToken cancellationToken)
        {
            var vehicleList = await _unitOfWork.Repository<Vehicle>().GetAllAsync();

            var classes = vehicleList
                .DistinctBy(x => x.ClassId)
                .Select(x => new ClassVM()
                {
                    Id = x.ClassId,
                    Name = x.Class
                }).ToList();

            if (!classes.Any()) throw new NotFoundException("No hay clases registrados");

            return classes;
        }
    }
}
