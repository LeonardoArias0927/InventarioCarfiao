using MediatR;
using System.ComponentModel.DataAnnotations;

namespace Finanzauto.Plaza.Application.Features.Vehicles.Commands.UpdateVehicle
{
    public class UpdateVehicleCommand : IRequest<Guid>
    {
        public Guid VehicleId { get; set; }
        public string? CodeFasecolda { get; set; }

        [StringLength(6)] // placa
        public string? LicencePlate { get; set; }
        public string? ModelId { get; set; }         // año 
        public string? Model { get; set; }         // año 
        public int? ServiceId { get; set; }       // publico , particular
        public string? BrandId { get; set; }         // Marca 
        public string? Brand { get; set; }         // Marca 

        [StringLength(50)]
        public string? ChassisNumber { get; set; }
        public int? OriginId { get; set; }        //Finanzauto, Fasecolda
        public string? ClassId { get; set; }
        public string? Class { get; set; }

        [StringLength(50)]
        public string? Engine { get; set; }      // Motor
        public DateTime? DateEntry { get; set; } // Fecha Ingreso
        public int? LineId { get; set; }        //Referencia 1
        public string? Line { get; set; }        //Referencia 3
        public string? CityCode { get; set; }        //Referencia 3

        [StringLength(150)]
        public string? MainColor { get; set; }   // Color Principal

        [StringLength(150)]
        public string? SecondaryColor { get; set; }
        public int? ConditionId { get; set; }     // Usado / Nuevo
        public Decimal? GrossValue { get; set; } // valor bruto / Valor Vehiculo 
        public Decimal? Interest { get; set; }   // interest
        public int? Term { get; set; }           // Plazo
        public int? StatusVehicleId { get; set; } // Por Publicar, libre, comprado, transaccion*

        [StringLength(500)]
        public string? UrlQR { get; set; }
        public int? TypeFuelId { get; set; }     // Tipo Combustible
        public int? OfficeId { get; set; }       // Sede
        public int? TypeBodyworkId { get; set; } // tipo carroceria

        [StringLength(30)]
        public string? Mileage { get; set; }     // Kilometraje
        public string? Description { get; set; }
        public int? TypeTransmissionId { get; set; }
        public int? TypeTractionId { get; set; }
        public string? Distplacement { get; set; } //cilindraje
        public string? Serie { get; set; } // numero de serie
        public int? Doors { get; set; } //Puertas
        public int? Capacity { get; set; } //Capacidad
        public string? VinNumber { get; set; } // ' numero de vin
        public decimal? BasicMaintenance { get; set; } // valor del mantenimiento basico
        public bool? ActiveGPS { get; set; } // Activar o desactivar GPS
        public string? CreateBy { get; set; }
        public decimal? PurchasePrice { get; set; } // Precio de compra

    }
}
