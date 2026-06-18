using System.Threading.Tasks;
using Microsoft.AspNetCore.Http;
using PC_STORE_MANAGEMENT_RETAIL_SYSTEM.Infrastructure.Security;

namespace PC_STORE_MANAGEMENT_RETAIL_SYSTEM.Web.Middleware
{
    public class JwtCookieMiddleware
    {
        private readonly RequestDelegate _next;

        public JwtCookieMiddleware(RequestDelegate next)
        {
            _next = next;
        }

        public async Task InvokeAsync(HttpContext context, JwtTokenGenerator tokenGenerator)
        {
            if (context.Request.Cookies.TryGetValue("X-JWT-Token", out string? token) && !string.IsNullOrEmpty(token))
            {
                var principal = tokenGenerator.ValidateToken(token);
                if (principal != null)
                {
                    context.User = principal;
                }
            }

            await _next(context);
        }
    }
}
