namespace CazuelaChapina.Api.Services
{
    public static class RoleAccessService
    {
        public static readonly Dictionary<string, string[]> RouteRoles = new()
        {
            { "/api/dashboard", new[] { "Administrador", "Supervisor" } },
            { "/api/tamales", new[] { "Administrador", "Supervisor", "Vendedor" } },
            { "/api/bebidas", new[] { "Administrador", "Supervisor", "Vendedor" } },
            { "/api/combos", new[] { "Administrador", "Supervisor", "Vendedor" } },
            { "/api/usuarios", new[] { "Administrador" } },
            { "/api/sucursales", new[] { "Administrador", "Supervisor" } },
            { "/api/inventario", new[] { "Administrador", "Supervisor" } },
            { "/api/ventas", new[] { "Administrador", "Supervisor", "Vendedor" } },
            { "/api/reportes", new[] { "Administrador", "Supervisor" } }
        };
    }
}
