using Finanzauto.Plaza.Domain.Common;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Finanzauto.Plaza.Domain
{
    public class Vehicle : BaseDomainModel
    {
        public Guid VehicleId { get; set; }
        public string? CodeFasecolda { get; set; }
        
        [StringLength(6)] // placa
        public string LicencePlate { get; set; }
        public bool? LicencePlatePair { get; set; }  // Placa par o impar
        [StringLength(150)]
        public string? ModelId { get; set; }         // año 
        [StringLength(15)]
        public string Model { get; set; }         // año 
        public int?  ServiceId { get; set; }       // publico , particular
        [StringLength(150)]
        public string BrandId { get; set; }         // Marca 
        [StringLength(150)]
        public string Brand { get; set; }         // Marca 
        
        [StringLength(50)]
        public string? ChassisNumber { get; set; }
        public int? OriginId { get; set; }        //Finanzauto, Fasecolda
        [StringLength(150)]
        public string ClassId { get; set; }
        [StringLength(250)]
        public string Class { get; set; }

        [StringLength(50)]
        public string? Engine { get; set; }      // Motor
        public DateTime? DateEntry { get; set; } // Fecha Ingreso
        public int? LineId { get; set; }        //Referencia 1
        [StringLength(100)]
        public string Line { get; set; }       //Referencia 1 - nombre
        public string? CityCode { get; set; }       //Matriculado en

        [StringLength(150)]
        public string? MainColor { get; set; }   // Color Principal

        [StringLength(150)]
        public string? SecondaryColor { get; set; }  
        public int? ConditionId { get; set; }     // Usado / Nuevo
        public Decimal? GrossValueInitial { get; set; } // valor bruto / Valor Vehiculo inicial, si se actualiza el valor no puede ser menor a este
        public Decimal? GrossValue { get; set; } // valor bruto / Valor Vehiculo 
        public Decimal RealValue { get; set; }   // valor real / Valor Venta
        public Decimal? InitialFee { get; set; } // Cuota inicial
        public Decimal? MonthlyFee { get; set; } // Cuota Mensual
        public int? Term { get; set; } // Plazo 
        public Decimal? Discount { get; set; } = 0; // % descuento
        public int? StatusVehicleId { get; set; } // Por Publicar, libre, comprado, transaccion*

        [StringLength(500)]
        public string? UrlQR { get; set; }
        public int? TypeFuelId { get; set; }     // Tipo Combustible
        public int? OfficeId { get; set; }       // Sede
        public int? TypeBodyworkId { get; set; } // tipo carroceria
        
        [StringLength(30)]
        public decimal? Mileage { get; set; }     // Kilometraje
        public string? Description { get; set; }
        public int? TypeTransmissionId { get; set; } // Automatica/Manual*
        public int? TypeTractionId { get; set; }
        public string? Distplacement { get; set; } //cilindraje
        public string? Serie { get; set; } // numero de serie
        public int? Doors { get; set; } //Puertas
        public int? Capacity { get; set; } //Capacidad
        public string? VinNumber { get; set; } // ' numero de vin
        public decimal? BasicMaintenance { get; set; } // valor del mantenimiento basico
        public decimal? AddValues { get; set; } // valor del mantenimiento basico
        public decimal? InsuraceFinancialProtection { get; set; } // Seguro de protección Financiera
        public decimal? AccidentInsurance { get; set; } // Seguro de accidentes
        public decimal? LifeInsurance { get; set; } // seguro de vida
        public decimal? UnlimitedWashes { get; set; } // Lavadas Ilimitadas
        public decimal? VhInsurance { get; set; } // seguro de vehiculo
        public decimal? AddPercentInsuranceVH { get; set; } // % adicional para el seguro vehiculo según marca
        public decimal? TotalInsurances { get; set; } // total seguros
        public bool? ActiveGPS { get; set; } // Activar o desactivar GPS
        public decimal? PurchasePrice { get; set; } // Precio de compra
        public string? Url360 { get; set; } // url vista 360
        public string? UrlMainImg { get; set; } // url imagen principal - vista 360

        public virtual StatusVehicle StatusVehicle { get; set; }
        public virtual TypeTransmission TypeTransmission { get; set; }
        public virtual Condition Condition { get; set; }
        public virtual TypeFuel TypeFuel { get; set; }
        public virtual Office Office { get; set; }
        public virtual TypeBodywork TypeBodywork { get; set; }
        public virtual Service Service { get; set; }
        public virtual Origin Origin { get; set; }
        public virtual TypeTraction TypeTraction { get; set; }
        public virtual ICollection<ColserautoVehicle> ColserautoVehicles { get; set; }

    }
}
