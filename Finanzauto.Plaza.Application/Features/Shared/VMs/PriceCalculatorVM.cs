using AutoMapper;
using AutoMapper.Features;
using Finanzauto.Plaza.Application.Contracts.Persistence;
using Finanzauto.Plaza.Application.Features.Vehicles.Commands.CreateVehicle;
using Finanzauto.Plaza.Domain;
using MediatR;
using Microsoft.Extensions.Logging;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Markup;

namespace Finanzauto.Plaza.Application.Features.Shared.VMs
{
    public class PriceCalculatorVM
    {
        public decimal GrossValue { get; set; }
        public decimal InitialFee { get; set; }
        public decimal Remaining { get; set; }
        public decimal? Features { get; set; }
        public decimal TotalClientPayment { get; set; }
        public int? Term { get; set; }
        public decimal InterestValue { get; set; }
        public decimal MonthlyFee { get; set; }
        public decimal RealValue { get; set; }

    }
}
