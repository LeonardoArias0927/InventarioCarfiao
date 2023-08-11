using Finanzauto.Plaza.Application.Features.Shared.Queries;
using Finanzauto.Plaza.Application.Features.Shared.VMs;
using MediatR;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Finanzauto.Plaza.Application.Features.Vehicles.Queries.PaginationVehiclesByFilters
{
    public class PaginationVehiclesByFiltersQuery : PaginationBaseQuery, IRequest<PaginationVM<VehicleVM>>
    {
        public Guid? VehicleId { get; set; }
        public Guid? VehicleIdExclude { get; set; }
        public string? CodeFasecolda { get; set; }
        public string? LicencePlate { get; set; }
        public bool? LicencePlatePair { get; set; } // Placa par o implar
        public string? ModelId { get; set; }         // año 
        public int? ServiceId { get; set; }       // publico , particular
        public string? BrandId { get; set; }         // Marca 
        public int? OriginId { get; set; }        //Finanzauto, Fasecolda
        public string? ClassId { get; set; }
        public string? ClassIds { get; set; }
        public DateTime? DateEntry { get; set; } // Fecha Ingreso
        public int? LineId { get; set; }        //Referencia 1
        public int? ConditionId { get; set; }    // Usado / Nuevo
        public int? StatusVehicleId { get; set; }// Por Publicar, libre, comprado, transaccion*
        public string? StatusVehicleIds { get; set; }// filtra por varios estatus a la vez
        public int? TypeFuelId { get; set; }     // Tipo Combustible
        public int? OfficeId { get; set; }       // Sede
        public int? TypeBodyworkId { get; set; } // tipo carroceria
        public int? TypeTransmissionId { get; set; } // Automatica/Manual*
        public int? TypeTractionId { get; set; }
        public decimal? PriceMin { get; set; } // Precio minimo
        public decimal? PriceMax { get; set; } // Precio Maximo 
        public decimal? FeeMin { get; set; } // cuota mensual minima
        public decimal? FeeMax { get; set; } // cuota mensual Maxima 
        public decimal? MileageMin { get; set; } // Precio minimo
        public decimal? MileageMax { get; set; } // Precio Maximo 
        public decimal? InitialFee { get; set; } // Cuota inicial
    }
}
