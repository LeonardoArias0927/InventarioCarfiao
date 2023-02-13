using Finanzauto.Plaza.Domain;

namespace Finanzauto.Plaza.Application.Specifications.ModuleAlerts
{
    public class AlertsSpecification : BaseSpecification<Alert>
    {
        public AlertsSpecification(string AddresseeId) : base(i => i.UserAddresseeId == AddresseeId)
        {
        }
    }
}
