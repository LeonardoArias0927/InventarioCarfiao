using Finanzauto.Plaza.Domain;
using MediatR;
using System.ComponentModel.DataAnnotations;
using System.Reflection;

namespace Finanzauto.Plaza.Application.Features.Shared.VMs
{
    public class VehicleVM
    {
        public Guid VehicleId { get; set; }
        public string CodeFasecolda { get; set; }

        [StringLength(6)] // placa
        public string LicencePlate { get; set; }
        public bool LicencePlatePair { get; set; }
        public string ModelId { get; set; }          // año 
        public string Model { get; set; }         
        public int ServiceId { get; set; }        // publico , particular
        public string Service { get; set; }      
        public string BrandId { get; set; }          // Marca 
        public string Brand { get; set; }      

        [StringLength(50)]
        public string ChassisNumber { get; set; }
        public int OriginId { get; set; }        //Finanzauto, Fasecolda
        public string Origin { get; set; }        //Finanzauto, Fasecolda
        public string ClassId { get; set; }
        public string Class { get; set; }

        [StringLength(50)]
        public string Engine { get; set; }      // Motor
        public DateTime DateEntry { get; set; } // Fecha Ingreso
        public int LineId { get; set; }        //Referencia 1
        public string Line { get; set; }       //Referencia 1 - nombre

        [StringLength(150)]
        public string MainColor { get; set; }   // Color Principal

        [StringLength(150)]
        public string SecondaryColor { get; set; }
        public int ConditionId { get; set; }     // Usado / Nuevo
        public string Condition { get; set; }     // Usado / Nuevo
        public Decimal? GrossValue { get; set; } // valor bruto / Valor Vehiculo 
        public Decimal RealValue { get; set; }   // valor real / Valor Venta
        public Decimal? InitialFee { get; set; } // Cuota inicial
        public Decimal? Discount { get; set; }   // % descuento
        public int StatusVehicleId { get; set; } // Por Publicar, libre, comprado, transaccion*
        public string StatusVehicle { get; set; } 

        [StringLength(500)]
        public string UrlQR { get; set; }
        public int TypeFuelId { get; set; }     // Tipo Combustible
        public string TypeFuel { get; set; }     // Tipo Combustible
        public int? OfficeId { get; set; }       // Sede
        public string Office { get; set; }       // Sede
        public int TypeBodyworkId { get; set; } // tipo carroceria
        public string TypeBodywork { get; set; } // tipo carroceria

        [StringLength(30)]
        public string Mileage { get; set; }     // Kilometraje
        public string? Description { get; set; }
        public int TypeTransmissionId { get; set; } // Automatica/Manual*
        public string TypeTransmission { get; set; } // Automatica/Manual*
        public int TypeTractionId { get; set; } 
        public string TypeTraction { get; set; }
        public string RouteImageMain { get; set; } // Ruta imagen principal

        public PriceCalculatorVM GetTotalValueVehicle(List<Feature> features,decimal featuresValue, decimal GrossValue,decimal InitialFee, decimal Term, decimal Interest )
        {
            PriceCalculatorVM priceCalculatorVM = new PriceCalculatorVM()
            {
                // LR | 2/10/2022 | Calcular valor restante del valor bruto - la cuota inicial
                Remaining = GrossValue - InitialFee,
                Term = (int?)Term
            };

            // LR | 21/10/2022 | Calculo valores adicionales
            decimal values = 0;
            if (features != null)
            {
                foreach (var item in features)
                {
                    // LR | 21/10/2022 | Calculo valor adicional por regla de 3 (ej: seguro cobra 1300 por millon)
                    decimal value = (decimal)(item.CalculationPeriod > 0 ? (item.Value * GrossValue) / item.CalculationPeriod : item.Value);
                    // LR | 21/10/2022 | Calculo acumulado cuando es valor fijo o cuando es por porcentaje
                    values += item.IsPorcentage ? (GrossValue * item.Value) / 100 : value;
                }
            }
            else
            {
                values = featuresValue;
            }
            
            // LR | 24/10/2022 | Calculo de intereses (por cuota)
            priceCalculatorVM.InterestValue = (priceCalculatorVM.Remaining * Interest) / 100;

            // LR | 24/10/2022 | Calculo del valor de la cuota
            priceCalculatorVM.MonthlyFee = ((priceCalculatorVM.Remaining + values) / Term) + priceCalculatorVM.InterestValue;

            // LR | 24/10/2022 | Calculo del valor total del vehiculo a pagar
            priceCalculatorVM.RealValue = (priceCalculatorVM.MonthlyFee * Term) ;

            return priceCalculatorVM;
        }
    }
}
