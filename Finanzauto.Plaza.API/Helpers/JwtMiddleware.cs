
using System.Security.Claims;
using Finanzauto.Plaza.Application.Contracts.Identity;

namespace WebsiteForms.Helpers
{
    public class JwtMiddleware
    {
        private readonly RequestDelegate _next;

        public JwtMiddleware(RequestDelegate next)
        {
            _next = next;
        }

        public async Task Invoke(HttpContext context, IAuthService userService)
        {
            // context.User ya viene validado (firma, expiración) por UseAuthentication / JwtBearer.
            var userId = context.User.FindFirst("Id")?.Value;
            var role = context.User.FindFirst(ClaimTypes.Role)?.Value;

            if (userId != null && role != null)
            {
                context.Items["User"] = userId;
                context.Items["Role"] = await userService.GetRoleIdByName(role);
            }

            await _next(context);
        }
    }
}
