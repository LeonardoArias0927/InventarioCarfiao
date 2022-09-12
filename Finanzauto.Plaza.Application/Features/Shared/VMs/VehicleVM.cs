using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Finanzauto.Plaza.Application.Features.Shared.VMs
{
    public class VehicleVM
    {
        public Guid VehicleId { get; set; }
        public int CodeFasecolda { get; set; }

        [StringLength(6)] // placa
        public string LicencePlate { get; set; }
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
        public int LineId1 { get; set; }        //Referencia 1
        public string Line1 { get; set; }       //Referencia 1 - nombre
        public int? LineId2 { get; set; }        //Referencia 2
        public string Line2 { get; set; }       //Referencia 2 - nombre
        public int? LineId3 { get; set; }        //Referencia 3
        public string Line3 { get; set; }       //Referencia 3 - nombre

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
        public string RouteImageMain { get; set; } // Ruta imagen principal
    }
}
