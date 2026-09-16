namespace Finanzauto.Plaza.Application.Contracts.Services
{
    public interface ICurrentUserService
    {
        public Guid? GetCurrentUserId();
    }
}
