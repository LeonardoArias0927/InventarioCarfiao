using Finanzauto.Plaza.Domain;

namespace Finanzauto.Plaza.Application.Specifications.ModuleAlerts
{
    public class ModuleAlertsSpecification : BaseSpecification<TypeRequestAlert>
    {
        public ModuleAlertsSpecification(string Id) : base(i => i.RoleId == Id)
        {
        }
    }
}
