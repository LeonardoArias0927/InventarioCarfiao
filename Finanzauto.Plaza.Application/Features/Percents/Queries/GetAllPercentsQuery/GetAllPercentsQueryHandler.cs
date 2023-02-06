using AutoMapper;
using Finanzauto.Plaza.Application.Contracts.Persistence;
using Finanzauto.Plaza.Application.Exceptions;
using Finanzauto.Plaza.Application.Features.Configurations.Queries.GetConfigurationByKey;
using Finanzauto.Plaza.Application.Features.Origins.Queries.GetAllOriginsQuery;
using Finanzauto.Plaza.Application.Features.Shared.VMs;
using Finanzauto.Plaza.Domain;
using MediatR;

namespace Finanzauto.Plaza.Application.Features.Percents.Queries.GetAllPercentsQuery
{
    public class GetAllPercentsQueryHandler : IRequestHandler<GetAllPercentsQuery, List<PercentVM>>
    {
        private readonly IUnitOfWork _unitOfWork;
        private readonly IMapper _mapper;
        private readonly IMediator _mediator;
        public GetAllPercentsQueryHandler(IUnitOfWork unitOfWork, IMapper mapper, IMediator mediator)
        {
            _unitOfWork = unitOfWork;
            _mapper = mapper;
            _mediator = mediator;
        }

        public async Task<List<PercentVM>> Handle(GetAllPercentsQuery request, CancellationToken cancellationToken)
        {

            var percents = _mediator.Send(new GetConfigurationByKeyQuery("PorcentajeAdicionalSeguroVehiculo")).Result.Value.Split(",").AsEnumerable().Select(x => new PercentVM()
            {
                Percent = Decimal.Parse(x)
            }).ToList();
            return percents;
        }
    }
}
