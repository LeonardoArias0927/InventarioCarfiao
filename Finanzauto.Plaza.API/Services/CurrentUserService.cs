using Finanzauto.Plaza.Application.Contracts.Services;

namespace Finanzauto.Plaza.API.Services
{
    public class CurrentUserService : ICurrentUserService
    {
        private readonly HttpContext? _httpContext;

        public CurrentUserService(IHttpContextAccessor httpContextAccessor)
        {
            _httpContext = httpContextAccessor.HttpContext;
        }

        public Guid? GetCurrentUserId()
        {
            if (_httpContext is null)
                return null;

            var claimValue = _httpContext.User?.Claims.FirstOrDefault(c => c.Type == "Id")?.Value;

            if (string.IsNullOrEmpty(claimValue))
                return null;

            if (Guid.TryParse(claimValue, out var userId))
                return userId;

            return null;
        }
    }
}
