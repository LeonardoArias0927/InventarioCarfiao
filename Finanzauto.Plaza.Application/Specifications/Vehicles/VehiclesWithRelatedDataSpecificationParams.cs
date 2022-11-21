using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Finanzauto.Plaza.Application.Specifications.Vehicles
{
    public class VehiclesWithRelatedDataSpecificationParams : SpecificationParams
    {
        public Guid? VehicleId { get; set; }
        public string? CodeFasecolda { get; set; }
        public string? LicencePlate { get; set; }
        public bool? LicencePlatePair { get; set; } // Placa par o impar
        public string ModelId { get; set; }         // año 
        public int? ServiceId { get; set; }       // publico , particular
        public string BrandId { get; set; }         // Marca 
        public int? OriginId { get; set; }        //Finanzauto, Fasecolda
        public string ClassId { get; set; }
        public DateTime? DateEntry { get; set; } // Fecha Ingreso
        public int? LineId { get; set; }        //Referencia 1
        public int? ConditionId { get; set; }    // Usado / Nuevo
        public int? StatusVehicleId { get; set; }// Por Publicar, libre, comprado, transaccion*
        public int? TypeFuelId { get; set; }     // Tipo Combustible
        public int? OfficeId { get; set; }       // Sede
        public int? TypeBodyworkId { get; set; } // tipo carroceria
        public int? TypeTransmissionId { get; set; } // Automatica/Manual*
        public int? TypeTractionId { get; set; } // Automatica/Manual*
        public decimal? PriceMin { get; set; } // Precio minimo
        public decimal? PriceMax { get; set; } // Precio Maximo 
        public decimal? MileageMin { get; set; } // Kilometraje minimo
        public decimal? MileageMax { get; set; } // Kilometraje Maximo 
        public decimal? InitialFee { get; set; } // Cuota Inicial
        public bool PagingEnable { get; set; } = true;
    }
}
