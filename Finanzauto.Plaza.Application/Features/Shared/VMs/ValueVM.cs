using System.ComponentModel.DataAnnotations;

namespace Finanzauto.Plaza.Application.Features.Shared.VMs
{
    public class ValueVM
    {
        public decimal? Total { get; set; }

        public ValueVM(decimal? total)
        {
            Total = total;
        }
    }
}
