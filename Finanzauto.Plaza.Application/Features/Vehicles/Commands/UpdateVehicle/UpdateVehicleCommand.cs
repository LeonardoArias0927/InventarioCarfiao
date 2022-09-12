using Finanzauto.Plaza.Domain;
using MediatR;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Finanzauto.Plaza.Application.Features.Vehicles.Commands.UpdateVehicle
{
    public class UpdateVehicleCommand : IRequest<Guid>
    {
        public Guid VehicleId { get; set; }
        public int CodeFasecolda { get; set; }

        [StringLength(6)] // placa
        public string? LicencePlate { get; set; }
        public int? ModelId { get; set; }         // año 
        public int? ServiceId { get; set; }       // publico , particular
        public int? BrandId { get; set; }         // Marca 

        [StringLength(50)]
        public string? ChassisNumber { get; set; }
        public int? OriginId { get; set; }        //Finanzauto, Fasecolda
        public int? ClassId { get; set; }

        [StringLength(50)]
        public string? Engine { get; set; }      // Motor
        public DateTime? DateEntry { get; set; } // Fecha Ingreso
        public int? LineId1 { get; set; }        //Referencia 1
        public int? LineId2 { get; set; }        //Referencia 2
        public int? LineId3 { get; set; }        //Referencia 3

        [StringLength(150)]
        public string? MainColor { get; set; }   // Color Principal

        [StringLength(150)]
        public string? SecondaryColor { get; set; }
        public int? ConditionId { get; set; }     // Usado / Nuevo
        public Decimal? GrossValue { get; set; } // valor bruto / Valor Vehiculo 
        public Decimal RealValue { get; set; }   // valor real / Valor Venta
        public Decimal? InitialFee { get; set; } // Cuota inicial
        public Decimal? Discount { get; set; }   // % descuento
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

    }
}
