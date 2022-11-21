using AutoMapper;
using AutoMapper.Features;
using Finanzauto.Plaza.Application.Contracts.Persistence;
using Finanzauto.Plaza.Application.Exceptions;
using Finanzauto.Plaza.Application.Features.Configurations.Queries.GetConfigurationByKey;
using Finanzauto.Plaza.Application.Features.Vehicles.Commands.CreateVehicle;
using Finanzauto.Plaza.Domain;
using MediatR;
using Microsoft.Extensions.Logging;
using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Net;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Markup;

namespace Finanzauto.Plaza.Application.Features.Shared.VMs
{
    public class PriceCalculatorVM
    {
        private readonly IMediator _mediator;
        private readonly IUnitOfWork _unitOfWork;

        public PriceCalculatorVM()
        {
        }
        public PriceCalculatorVM(IUnitOfWork unitOfWork, IMediator mediator)
        {
            _unitOfWork = unitOfWork;
            _mediator = mediator;
        }
        public decimal GrossValue { get; set; }
        public decimal InitialFee { get; set; }
        public decimal Remaining { get; set; }
        public int? Term { get; set; }
        public decimal MonthlyFee { get; set; }
        public decimal RealValue { get; set; }
        public decimal InterestValue { get; set; }

        public async Task<PriceCalculatorVM> GetTotalValueVehicleAsync(decimal GrossValue, decimal InitialFee, int? Term, decimal Interest)
        {
            PriceCalculatorVM priceCalculatorVM = new PriceCalculatorVM()
            {
                // LR | 2/10/2022 | Calcular valor restante del valor bruto - la cuota inicial
                Remaining = GrossValue - InitialFee,
                Term = Term
            };

            List<Feature> features = (List<Feature>)await _unitOfWork.Repository<Feature>().GetAllAsync();

            if (Interest == 0)
            {
                if (!Boolean.Parse(_mediator.Send(new GetConfigurationByKeyQuery("TasaGaviota")).Result.Value))
                {
                    Interest = Decimal.Parse(_mediator.Send(new GetConfigurationByKeyQuery("PorcentajeInteresVehiculo")).Result.Value);
                }
                else
                {
                    string servicioGaviota = _mediator.Send(new GetConfigurationByKeyQuery("ServicioTasaGaviota")).Result.Value;
                    if (String.IsNullOrEmpty(servicioGaviota) || servicioGaviota.Split(",").Count() == 0)
                        throw new BadRequestException("Error: la configuracion del servicio para obtener las tasas de interes no existe o no tiene el formato correcto" +
                                                      ", por favor verifique la tabla de configuración. Key [ServicioTasaGaviota]");

                    string LetraTasaGaviota = _mediator.Send(new GetConfigurationByKeyQuery("LetraTasaGaviota")).Result.Value;
                    if (String.IsNullOrEmpty(LetraTasaGaviota))
                        throw new BadRequestException("Error: no existe la llave [LetraTasaGaviota] o no tiene valor en la tabla de configuración.");


                    var url = servicioGaviota.Split(",")[0];
                    var _request = (HttpWebRequest)WebRequest.Create(url);
                    _request.Method = "GET";
                    _request.ContentType = "application/json";
                    _request.Accept = "application/json";
                    _request.Headers.Add(servicioGaviota.Split(",")[1], servicioGaviota.Split(",")[2]);

                    List<TasaGaviotaVM> modelo = new List<TasaGaviotaVM>();
                    try
                    {
                        using (WebResponse _response = _request.GetResponse())
                        {
                            using (Stream strReader = _response.GetResponseStream())
                            {
                                //if (strReader == null) return;
                                using (StreamReader objReader = new StreamReader(strReader))
                                {
                                    string responseBody = objReader.ReadToEnd();
                                    modelo = JsonConvert.DeserializeObject<List<TasaGaviotaVM>>(responseBody);
                                }
                            }
                        }
                    }
                    catch (WebException ex)
                    {
                        throw new BadRequestException("Error: " + ex.Message);
                    }
                    // (taza)
                    Interest = modelo.FirstOrDefault(m => m.Id == LetraTasaGaviota).Value / 10;
                }
            }

            // LR | 21/10/2022 | Calculo valores adicionales
            decimal values = 0;
            foreach (var item in features)
            {
                // LR | 21/10/2022 | Calculo valor adicional por regla de 3 (ej: seguro cobra 1300 por millon)
                decimal value = (decimal)(item.CalculationPeriod > 0 ? (item.Value * priceCalculatorVM.Remaining) / item.CalculationPeriod : item.Value);
                // LR | 21/10/2022 | Calculo acumulado cuando es valor fijo o cuando es por porcentaje
                values += item.IsPorcentage ? (priceCalculatorVM.Remaining * item.Value) / 100 : value;
            }

            // LR | 24/10/2022 | Calculo de intereses (por cuota)
            //priceCalculatorVM.InterestValue = (priceCalculatorVM.Remaining * Interest) / 100;

            // LR | 16/11/2022 | Calculo de intereses (Taza amortización para calculo de intereses total)
            double capital = 0;
            decimal intereses = 0;
            decimal cuota = 0;
            decimal saldo = priceCalculatorVM.Remaining;
            for (int i = 0; i < Term; i++)
            {
                double taza = (double)Interest;
                double iTaza = Math.Pow((double)(1 + Interest), i);
                capital += (taza * iTaza) * (double)priceCalculatorVM.Remaining / (Math.Pow((double)(1 + Interest), (double)Term) - 1);
                intereses += Interest * saldo;
                saldo = priceCalculatorVM.Remaining - (decimal)capital;
                cuota = i == 0 ? Math.Round((decimal)capital, 0) + Math.Round(intereses, 0) : cuota;
            }


            // LR | 24/10/2022 | Calculo del valor de la cuota
            priceCalculatorVM.MonthlyFee = cuota + values;

            // LR | 24/10/2022 | Calculo del valor total del vehiculo a pagar
            priceCalculatorVM.RealValue = (priceCalculatorVM.MonthlyFee * (decimal)Term);
            return priceCalculatorVM;
        }

    }
}
