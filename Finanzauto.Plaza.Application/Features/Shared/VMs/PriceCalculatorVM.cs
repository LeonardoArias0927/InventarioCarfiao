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
using System.Globalization;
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
        public PriceCalculatorVM(IMediator mediator)
        {
            _mediator = mediator;
        }
        public PriceCalculatorVM(IUnitOfWork unitOfWork, IMediator mediator)
        {
            _unitOfWork = unitOfWork;
            _mediator = mediator;
        }
        public decimal GrossValue { get; set; }
        public int InitialFee { get; set; }
        public decimal Remaining { get; set; }
        public int? Term { get; set; }
        public decimal MonthlyFee { get; set; }
        public decimal RealValue { get; set; }
        public decimal Rate { get; set; }
        public string RateId { get; set; }
        public decimal AddValues { get; set; } // valores adicionales
        public decimal? InsuraceFinancialProtection { get; set; } // Seguro de protección Financiera
        public decimal? AccidentInsurance { get; set; } // Seguro de accidentes
        public decimal? LifeInsurance { get; set; } // seguro de vida
        public decimal? UnlimitedWashes { get; set; } // Lavadas Ilimitadas
        public decimal? AddPercentInsuranceVH { get; set; } // Porcentage adicional segun tipo, marca vehiculo  para el seguro de VH
        public decimal? VhInsurance { get; set; } 
        public decimal? TotalInsurances { get; set; } 
        public decimal? Interest { get; set; } 

        public async Task<PriceCalculatorVM> GetTotalValueVehicleAsync(decimal GrossValue, int InitialFee, int? Term, decimal Tasa
            , decimal BasicMaintenance, decimal PrimaMin, decimal rates, decimal iva, decimal AddPercentInsuranceVH)
        {
            PriceCalculatorVM priceCalculatorVM = new PriceCalculatorVM()
            {
                // LR | 2/10/2022 | Calcular valor restante del valor bruto - la cuota inicial
                Remaining = Math.Round(GrossValue - InitialFee,0),
                Term = Term
            };

            List<Feature> features = (List<Feature>)await _unitOfWork.Repository<Feature>().GetAllAsync();
            // 1. Tasa
            if (Tasa == 0)
            {
                var result = getRate();
                Tasa = result.Item1;
                priceCalculatorVM.RateId = result.Item2;
            }
            if (Tasa <= 0)
                throw new BadRequestException("No se pudo determinar la tasa de interés del vehículo. Verifique las llaves de configuración [PorcentajeInteresVehiculo]/[TasaGaviota].");

            // 2. intereses, 
            // LR | 16/11/2022 | Calculo de intereses (Taza amortización para calculo de intereses total)
            double capital = 0;
            decimal intereses = 0;
            decimal cuota = 0;
            decimal saldo = priceCalculatorVM.Remaining;
            for (int i = 0; i < Term; i++)
            {
                double taza = (double)Tasa;
                double iTaza = Math.Pow((double)(1 + Tasa), i);
                capital += Math.Round((taza * iTaza) * (double)priceCalculatorVM.Remaining / (Math.Pow((double)(1 + Tasa), (double)Term) - 1),7);
                intereses += Math.Round(Tasa * saldo,8);
                saldo = priceCalculatorVM.Remaining - (decimal)capital;
                cuota = i == 0 ? (decimal)capital + intereses : cuota;
            }

            decimal VhInsurance = ((GrossValue * rates) * (iva)) * 12;
            VhInsurance = (VhInsurance * (AddPercentInsuranceVH / 100)) + VhInsurance;
            VhInsurance = VhInsurance < PrimaMin ? PrimaMin : (VhInsurance / 12);
            priceCalculatorVM.VhInsurance = VhInsurance;
            // LR | 21/10/2022 | Calculo valores adicionales (seguros, mantenimientos, lavadas ilimitadas)
            decimal seguroAccidentes = 0;
            decimal seguroVida = 0;
            decimal spf = 0;
            decimal values = 0;
            foreach (var item in features)
            {
                if (item.Active)
                {
                    decimal value = 0;
                    if (item.Name == "Seguro de vida"){
                        value = (decimal)(item.Value /item.CalculationPeriod);
                        decimal baseVida = Math.Round((decimal)(priceCalculatorVM.Remaining + intereses + (VhInsurance * priceCalculatorVM.Term)),7);
                        seguroVida = baseVida * value;
                        value = seguroVida;
                    } else if (item.Name == "Seguro Protección financiera"){
                        spf = item.Value;
                    }else{
                        seguroAccidentes = item.Name == "Seguro Accidentes" ? item.Value : seguroAccidentes;
                        // LR | 21/10/2022 | Calculo valor adicional por regla de 3 (ej: seguro cobra 1300 por millon)
                        value = (decimal)(item.CalculationPeriod > 0 ? (item.Value * item.CalculationPeriod) * priceCalculatorVM.Remaining : item.Value);
                    }

                    priceCalculatorVM.InsuraceFinancialProtection = priceCalculatorVM.InsuraceFinancialProtection == 0 ? item.Name == "Seguro Protección financiera" ? spf : 0 : priceCalculatorVM.InsuraceFinancialProtection;
                    priceCalculatorVM.AccidentInsurance = seguroAccidentes;
                    priceCalculatorVM.LifeInsurance = priceCalculatorVM.LifeInsurance == 0 || priceCalculatorVM.UnlimitedWashes == null ?  
                                                            item.Name == "Seguro de vida" ? 
                                                                item.IsPorcentage ? (priceCalculatorVM.Remaining * item.Value) / 100 : value 
                                                            :0 
                                                      : priceCalculatorVM.LifeInsurance;
                    priceCalculatorVM.UnlimitedWashes = priceCalculatorVM.UnlimitedWashes == 0 || priceCalculatorVM.UnlimitedWashes == null ? item.Name == "Lavadas Ilimitadas" ? value : 0 : priceCalculatorVM.UnlimitedWashes;

                    // LR | 21/10/2022 | Calculo acumulado cuando es valor fijo o cuando es por porcentaje
                    values += item.IsPorcentage && item.Name != "Seguro Protección financiera" && item.Name == "Seguro de vida" ? 
                                (priceCalculatorVM.Remaining * item.Value) / 100 : value;
                }
            }

            values += BasicMaintenance + VhInsurance;//313

            // LR | 16/12/2022 | Calculos seguro proteccion financiera
            if (spf > 0)
            values += Math.Round((seguroAccidentes + seguroVida + VhInsurance + cuota) * spf,8) ;


            // LR | 24/10/2022 | Calculo del valor de la cuota (cuota con intereses, mas valores adicionales)
            priceCalculatorVM.MonthlyFee = Math.Round(cuota + values,0,MidpointRounding.AwayFromZero);
            priceCalculatorVM.Rate = Tasa;
            priceCalculatorVM.TotalInsurances = (seguroAccidentes + seguroVida + VhInsurance);
            priceCalculatorVM.Interest = intereses;

            // LR | 24/10/2022 | Calculo del valor total del vehiculo a pagar
            priceCalculatorVM.RealValue = Math.Round(((cuota + values) * (decimal)Term) , 0, MidpointRounding.AwayFromZero);
            return priceCalculatorVM;
        }
        //LR | 16/12/2022 | Obtener tasa de gaviota o tasa por defecto
        public Tuple<decimal, string> getRate()
        {
            decimal Tasa = 0;
            string LetraTasaGaviota = "";
            if (!Boolean.Parse(_mediator.Send(new GetConfigurationByKeyQuery("TasaGaviota")).Result.Value))
            {
                Tasa = Decimal.Parse(_mediator.Send(new GetConfigurationByKeyQuery("PorcentajeInteresVehiculo")).Result.Value);
            }
            else
            {
                string servicioGaviota = _mediator.Send(new GetConfigurationByKeyQuery("ServicioTasaGaviota")).Result.Value;
                if (String.IsNullOrEmpty(servicioGaviota) || servicioGaviota.Split(",").Count() == 0)
                    throw new BadRequestException("La configuración del servicio para obtener las tasas de interés no existe o no tiene el formato correcto" +
                                                  ", por favor verifique la tabla de configuración. Key [ServicioTasaGaviota]");

                LetraTasaGaviota = _mediator.Send(new GetConfigurationByKeyQuery("LetraTasaGaviota")).Result.Value;
                if (String.IsNullOrEmpty(LetraTasaGaviota))
                    throw new BadRequestException("No existe la llave de configuración [LetraTasaGaviota] o no tiene valor.");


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
                    Tasa = Decimal.Parse(_mediator.Send(new GetConfigurationByKeyQuery("PorcentajeInteresVehiculo")).Result.Value);
                    return Tuple.Create(Tasa, LetraTasaGaviota);
                }

                Tasa = decimal.Parse(modelo.FirstOrDefault(m => m.Id == LetraTasaGaviota).Value);
                Tasa = Tasa > 3 ? Tasa / 10000 : Tasa / 10;
            }
            return Tuple.Create(Tasa, LetraTasaGaviota);
        }

    }
}
