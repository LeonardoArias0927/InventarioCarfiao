namespace Finanzauto.Plaza.Application.Contracts.Services
{
    public interface IDashboardNotifier
    {
        Task NotifyDashboardUpdated(CancellationToken cancellationToken = default);
    }
}
