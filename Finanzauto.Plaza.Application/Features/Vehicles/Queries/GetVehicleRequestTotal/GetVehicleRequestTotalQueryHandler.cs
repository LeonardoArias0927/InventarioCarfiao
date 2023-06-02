using AutoMapper;
using Finanzauto.Plaza.Application.Contracts.Persistence;
using Finanzauto.Plaza.Application.Features.Shared.VMs;
using Finanzauto.Plaza.Application.Features.Vehicles.Queries.GetVehicleById;
using Finanzauto.Plaza.Application.Specifications.Images;
using Finanzauto.Plaza.Application.Specifications.Requests;
using Finanzauto.Plaza.Application.Specifications.Vehicles;
using Finanzauto.Plaza.Domain;
using MediatR;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Finanzauto.Plaza.Application.Features.Vehicles.Queries.GetVehicleRequestTotal
{
    public class GetVehicleRequestTotalQueryHandler : IRequestHandler<GetVehicleRequestTotalQuery, ValueVM>
    {
        private readonly IUnitOfWork _unitOfWork;
        private readonly IMapper _mapper;
        private readonly IMediator _mediator;
        public GetVehicleRequestTotalQueryHandler(IUnitOfWork unitOfWork, IMapper mapper, IMediator mediator)
        {
            _unitOfWork = unitOfWork;
            _mapper = mapper;
            _mediator = mediator;
        }

        public async Task<ValueVM> Handle(GetVehicleRequestTotalQuery request, CancellationToken cancellationToken)
        {
            ValueVM valueVm = new ValueVM(0);

            var spec = new RequestsWithRelatedDataSpecification(new RequestsWithRelatedDataSpecificationParams() { VehicleId = request.VehicleId});
            var requests = await _unitOfWork.Repository<Request>().GetAllWithSpec(spec);

            foreach (var item in requests)
                valueVm.Total += item.Total?? 0; 

            return valueVm;
        }
    }
}
