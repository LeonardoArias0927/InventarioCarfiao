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
        public int? CodeFasecolda { get; set; }
        public string? LicencePlate { get; set; }
        public int? ModelId { get; set; }         // año 
        public int? ServiceId { get; set; }       // publico , particular
        public int? BrandId { get; set; }         // Marca 
        public int? OriginId { get; set; }        //Finanzauto, Fasecolda
        public int? ClassId { get; set; }
        public DateTime? DateEntry { get; set; } // Fecha Ingreso
        public int? LineId1 { get; set; }        //Referencia 1
        public int? LineId2 { get; set; }        //Referencia 2
        public int? LineId3 { get; set; }        //Referencia 3
        public int? ConditionId { get; set; }    // Usado / Nuevo
        public int? StatusVehicleId { get; set; }// Por Publicar, libre, comprado, transaccion*
        public int? TypeFuelId { get; set; }     // Tipo Combustible
        public int? OfficeId { get; set; }       // Sede
        public int? TypeBodyworkId { get; set; } // tipo carroceria
        public int? TypeTransmissionId { get; set; } // Automatica/Manual*
    }
}
