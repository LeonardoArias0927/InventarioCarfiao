using AutoMapper;
using Finanzauto.Plaza.Application.Contracts.Persistence;
using Finanzauto.Plaza.Application.Exceptions;
using Finanzauto.Plaza.Application.Features.Configurations.Queries.GetConfigurationByKey;
using Finanzauto.Plaza.Application.Features.Vehicles.Commands.UpdateVehicle;
using Finanzauto.Plaza.Application.Specifications.Requests;
using Finanzauto.Plaza.Domain;
using MediatR;
using Microsoft.Extensions.Logging;
using Newtonsoft.Json;
using System.ComponentModel.DataAnnotations;
using System.Net;
using System.Reflection;

namespace Finanzauto.Plaza.Application.Features.Shared.VMs
{
    public class VehicleVM : BaseVM
    {
        public Guid VehicleId { get; set; }
        public string ?CodeFasecolda { get; set; }

        [StringLength(6)] // placa
        public string LicencePlate { get; set; }
        public bool? LicencePlatePair { get; set; }
        public string ModelId { get; set; }          // año 
        public string Model { get; set; }
        public int ?ServiceId { get; set; }        // publico , particular
        public string? Service { get; set; }
        public string? BrandId { get; set; }          // Marca 
        public string Brand { get; set; }

        [StringLength(50)]
        public string? ChassisNumber { get; set; }
        public int? OriginId { get; set; }        //Finanzauto, Fasecolda
        public string? Origin { get; set; }        //Finanzauto, Fasecolda
        public string ?ClassId { get; set; }
        public string Class { get; set; }

        [StringLength(50)]
        public string? Engine { get; set; }      // Motor
        public DateTime? DateEntry { get; set; } // Fecha Ingreso

        
        public int? LineId { get; set; }        //Referencia 1
        public string Line { get; set; }       //Referencia 1 - nombre
        public string? CityCode { get; set; }
        public string? CityName { get; set; }

        [StringLength(150)]
        public string? MainColor { get; set; }   // Color Principal

        [StringLength(150)]
        public string? SecondaryColor { get; set; }
        public int? ConditionId { get; set; }     // Usado / Nuevo
        public string? Condition { get; set; }     // Usado / Nuevo
        public Decimal? GrossValueInitial { get; set; } // valor bruto / Valor Vehiculo 
        public Decimal? GrossValue { get; set; } // valor bruto / Valor Vehiculo 
        public Decimal RealValue { get; set; }   // valor real / Valor Venta
        public int? InitialFee { get; set; } // Cuota inicial
        public Decimal? MonthlyFee { get; set; }   // cuota mensual
        public Decimal? Interest { get; set; }   // interest
        public int? Term { get; set; }
        public Decimal? Discount { get; set; }   // % descuento
        public int? StatusVehicleId { get; set; } // Por Publicar, libre, comprado, transaccion*
        public string? StatusVehicle { get; set; }

        [StringLength(500)]
        public string? UrlQR { get; set; }
        public int? TypeFuelId { get; set; }     // Tipo Combustible
        public string? TypeFuel { get; set; }     // Tipo Combustible
        public int? OfficeId { get; set; }       // Sede
        public string? Office { get; set; }       // Sede
        public int? TypeBodyworkId { get; set; } // tipo carroceria
        public string? TypeBodywork { get; set; } // tipo carroceria

        //[StringLength(30)]
        public decimal? Mileage { get; set; }     // Kilometraje
        public string? Description { get; set; }
        public int? TypeTransmissionId { get; set; } // Automatica/Manual*
        public string? TypeTransmission { get; set; } // Automatica/Manual*
        public int? TypeTractionId { get; set; }
        public string? TypeTraction { get; set; }
        public string? Distplacement { get; set; } //cilindraje
        public string? Serie { get; set; } // numero de serie
        public int? Doors { get; set; } //Puertas
        public int? Capacity { get; set; } //Capacidad
        public string? VinNumber { get; set; } // ' numero de vin
        public string? RouteImageMain { get; set; } // Ruta imagen principal
        public decimal? VHInsurance { get; set; } // Seguro de vehiculo
        public decimal? BasicMaintenance { get; set; } // valor del mantenimiento basico
        public decimal? AddValues { get; set; } // valor del mantenimiento basico
        public decimal? GPSValue { get; set; } // valor del mantenimiento basico
        public decimal? Rate { get; set; } // valor del mantenimiento basico
        public decimal? InsuraceFinancialProtection { get; set; } // Seguro de protección Financiera
        public decimal? AccidentInsurance { get; set; } // Seguro de accidentes
        public decimal? LifeInsurance { get; set; } // seguro de vida
        public decimal? UnlimitedWashes { get; set; } // Lavadas Ilimitadas
        public decimal? AddPercentInsuranceVH { get; set; } // Lavadas Ilimitadas
        public decimal? TotalInsurances { get; set; } // total seguros
        public bool? ActiveGPS { get; set; } // Activar o desactivar GPS
        public decimal? PurchasePrice { get; set; } // Precio de compra
        public string? Url360 { get; set; } // url vista 360
        public string? UrlMainImg { get; set; } // url imagen principal - vista 360

        // Datos internos que no deben salir a usuarios sin sesión (los clientes finales no inician sesión)
        public void HideInternalFields()
        {
            ChassisNumber = VinNumber = Engine = Serie = null;
            PurchasePrice = GrossValueInitial = null;
            CreatedBy = LastModifiedBy = null;
            CreatedDate = LastModifiedDate = null;
        }
    }
}