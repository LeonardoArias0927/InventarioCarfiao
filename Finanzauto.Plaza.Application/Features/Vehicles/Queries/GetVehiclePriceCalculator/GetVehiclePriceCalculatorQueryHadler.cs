using AutoMapper;
using AutoMapper.Features;
using Finanzauto.Plaza.Application.Contracts.Persistence;
using Finanzauto.Plaza.Application.Exceptions;
using Finanzauto.Plaza.Application.Features.Configurations.Queries.GetConfigurationByKey;
using Finanzauto.Plaza.Application.Features.Shared.VMs;
using Finanzauto.Plaza.Application.Features.Vehicles.Commands.UpdateVehicle;
using Finanzauto.Plaza.Domain;
using MediatR;
using Microsoft.Extensions.Logging;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Finanzauto.Plaza.Application.Features.Vehicles.Queries.GetVehiclePriceCalculator
{
    public class GetVehiclePriceCalculatorQueryHadler : IRequestHandler<GetVehiclePriceCalculatorQuery, PriceCalculatorVM>
    {
        private readonly IUnitOfWork _unitOfWork;
        private readonly IMediator _mediator;
        private readonly IMapper _mapper;
        private readonly ILogger<UpdateVehicleCommandHandler> _logger;

        public GetVehiclePriceCalculatorQueryHadler(IUnitOfWork unitOfWork, IMapper mapper, ILogger<UpdateVehicleCommandHandler> logger, IMediator mediator)
        {
            _unitOfWork = unitOfWork;
            _mapper = mapper;
            _logger = logger;
            _mediator = mediator;
        }

        public async Task<PriceCalculatorVM> Handle(GetVehiclePriceCalculatorQuery request, CancellationToken cancellationToken)
        {
            PriceCalculatorVM priceCalculatorVM = new PriceCalculatorVM()
            {
                GrossValue = request.GrossValue,
                InitialFee = request.InitialFee,
                Remaining = request.GrossValue - request.InitialFee,
                Features = request.Features,
                Term = request.Term,
                InterestValue = request.Interest,
            };

            PriceCalculatorVM priceCalculator = new VehicleVM().GetTotalValueVehicle(null, (decimal)priceCalculatorVM.Features, request.GrossValue, request.InitialFee, (decimal)request.Term, request.Interest);

            priceCalculatorVM.RealValue = priceCalculator.RealValue;
            priceCalculatorVM.MonthlyFee = priceCalculator.MonthlyFee;

            return priceCalculatorVM;

        }
    }
}
