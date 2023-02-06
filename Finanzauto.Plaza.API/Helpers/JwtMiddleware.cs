
using Finanzauto.Plaza.Application.Contracts.Identity;

namespace WebsiteForms.Helpers
{
    public class JwtMiddleware
    {
        private readonly RequestDelegate _next;
        private readonly JwtUtils _jwtUtils;

        public JwtMiddleware(RequestDelegate next, JwtUtils jwtUtils)
        {
            _next = next;
            _jwtUtils = jwtUtils;
        }

        public async Task Invoke(HttpContext context, IAuthService userService)
        {
            var token = context.Request.Headers["Authorization"].FirstOrDefault()?.Split(" ").Last();
            var user = _jwtUtils.Verify(token);

            if (user != null)
            {
                context.Items["User"] = user.Item1;
                string roleId = userService.GetRoleIdByName(user.Item2).Result;
                context.Items["Role"] = roleId;
            }

            await _next(context);
        }
    }
}
