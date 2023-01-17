namespace Finanzauto.Plaza.Application.Features.Shared.VMs
{
    public class AlertVM
    {
        public bool OverallReading { get; set; }
        public List<TypeRequestAlertVM> ModuleAlerts { get; set; }
    }
}
