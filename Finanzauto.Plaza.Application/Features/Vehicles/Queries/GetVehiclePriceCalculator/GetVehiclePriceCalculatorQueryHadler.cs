using AutoMapper;
using AutoMapper.Features;
using Finanzauto.Plaza.Application.Contracts.Persistence;
using Finanzauto.Plaza.Application.Contracts.Services;
using Finanzauto.Plaza.Application.Exceptions;
using Finanzauto.Plaza.Application.Extensions;
using Finanzauto.Plaza.Application.Features.Configurations.Queries.GetConfigurationByKey;
using Finanzauto.Plaza.Application.Features.Shared.VMs;
using Finanzauto.Plaza.Application.Features.Vehicles.Commands.UpdateVehicle;
using Finanzauto.Plaza.Application.Models.Services.CreditSimulator;
using Finanzauto.Plaza.Application.Models.Services.CreditSimulator.Request;
using Finanzauto.Plaza.Application.Models.Services.CreditSimulator.Response;
using Finanzauto.Plaza.Domain;
using MediatR;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Options;
using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Finanzauto.Plaza.Application.Features.Vehicles.Queries.GetVehiclePriceCalculator
{
    public class GetVehiclePriceCalculatorQueryHadler : IRequestHandler<GetVehiclePriceCalculatorQuery, PriceCalculatorVM>
    {
        private readonly IUnitOfWork _unitOfWork;
        private readonly ILogger<UpdateVehicleCommandHandler> _logger;
        private readonly ICreditSimulatorAdapter _creditSimulatorAdapter;

        public GetVehiclePriceCalculatorQueryHadler(IUnitOfWork unitOfWork, IMapper mapper, ILogger<UpdateVehicleCommandHandler> logger, ICreditSimulatorAdapter creditSimulatorAdapter)
        {
            _unitOfWork = unitOfWork;
            _logger = logger;
            _creditSimulatorAdapter = creditSimulatorAdapter;
        }

        public async Task<PriceCalculatorVM> Handle(GetVehiclePriceCalculatorQuery request, CancellationToken cancellationToken)
        {
            Vehicle vehicle = _unitOfWork.Repository<Vehicle>().GetByIdAsync(request.VehicleId).Result;

            var zone = _unitOfWork.Repository<City>().GetAllAsync().Result.FirstOrDefault(x => x.Code == vehicle.CityCode).Zone;
            //LR | por defecto se coloca la zona 1 (bogotá, cundinamarca)
            zone = zone == 0 || zone == null ? 1 : zone;
            var rates = _unitOfWork.Repository<Rate>().GetAllAsync()
                .Result.FirstOrDefault(x => (Int32.Parse(vehicle.Model) >= Int32.Parse(x.ModelMin) && Int32.Parse(vehicle.Model) >= Int32.Parse(x.ModelMin))
                                       && x.ClassId.Split(",").Contains(vehicle.ClassId)
                                       && x.Zone == zone).Percent;

            var priceCalculatorVM = await _creditSimulatorAdapter.CalculateVehiclePrices(vehicle, rates, request.InitialFee, request.Term);

            return priceCalculatorVM;
        }
    }
}
