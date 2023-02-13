namespace Finanzauto.Plaza.Application.Features.Shared.VMs
{
    public class AlertVM
    {
        public bool OverallReading { get; set; }
        public List<ModuleAlertVM> ModuleAlerts { get; set; }
    }
}
