using System.Security.Claims;
using Serilog.Context;

namespace Finanzauto.Plaza.API.Middleware
{
    public sealed class LogUserNameMiddleware
    {
        // Claims que emite esta API: "Id" (Guid del usuario, ver AuthService) y el email
        private const string UserIdClaim = "Id";
        private const string UserNameClaim = ClaimTypes.Email;

        private readonly RequestDelegate _next;

        public LogUserNameMiddleware(RequestDelegate next) => _next = next;

        public async Task Invoke(HttpContext context)
        {
            var isAuthenticated = context.User.Identity?.IsAuthenticated ?? false;

            Guid? userId = isAuthenticated && Guid.TryParse(context.User.FindFirstValue(UserIdClaim), out var id) ? id : null;
            var userName = isAuthenticated
                ? context.User.FindFirstValue(UserNameClaim) ?? context.User.FindFirstValue("email")
                : null;

            using (LogContext.PushProperty("UserIsAuthenticated", isAuthenticated))
            using (LogContext.PushProperty("UserId", userId))
            using (LogContext.PushProperty("UserName", userName))
            {
                await _next(context);
            }
        }
    }
}
