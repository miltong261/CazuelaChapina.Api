using CazuelaChapina.Api.Services;

namespace CazuelaChapina.Api.Middleware
{
    public class RoleMiddleware
    {
        private readonly RequestDelegate _next;

        private readonly string[] _publicPaths = new[] { "/api/auth/login", "/api/auth/me" };

        public RoleMiddleware(RequestDelegate next)
        {
            _next = next;
        }

        public async Task InvokeAsync(HttpContext context)
        {
            var path = context.Request.Path.Value?.ToLower();

            if (path != null && _publicPaths.Contains(path)) {
                await _next(context);
                return;
            }

            var user = context.User;

            if (!user.Identity?.IsAuthenticated ?? true) {
                context.Response.StatusCode = StatusCodes.Status401Unauthorized;
                await context.Response.WriteAsync("No autenticado");
                return;
            }

            var rolClaim = user.Claims.FirstOrDefault(c => c.Type == "rol")?.Value;

            if (rolClaim == null) {
                context.Response.StatusCode = StatusCodes.Status403Forbidden;
                await context.Response.WriteAsync("Rol no encontrado");
                return;
            }

            if (rolClaim == "Administrador") {
                await _next(context);
                return;
            }

            if (path != null && RoleAccessService.RouteRoles.TryGetValue(path, out var allowedRoles)) {
                Console.WriteLine(rolClaim);
                if (!allowedRoles.Contains(rolClaim)) {
                    context.Response.StatusCode = StatusCodes.Status403Forbidden;
                    await context.Response.WriteAsync("No tienes permisos para esta ruta");
                    return;
                }
            }

            await _next(context);
        }
    }
}
