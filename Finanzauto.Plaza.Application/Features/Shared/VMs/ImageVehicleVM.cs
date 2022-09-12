using Finanzauto.Plaza.Domain;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Finanzauto.Plaza.Application.Features.Shared.VMs
{
    public class ImageVehicleVM
    {
        public int AmoundUploaded { get; set; } // cantidad de imagenes cargadas
        public bool StatusUpload { get; set; }
        public List<Image> Images { get; set; }
    }
}
