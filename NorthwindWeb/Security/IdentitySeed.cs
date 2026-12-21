using Microsoft.AspNetCore.Identity;

namespace NorthwindWeb.Security;

public static class IdentitySeed
{
    public static async Task RunAsync(
        IServiceProvider provider, IConfiguration settings, IWebHostEnvironment env)
    {
        using var scope = provider.CreateScope();
        var logger = scope.ServiceProvider
            .GetRequiredService<ILoggerFactory>()
            .CreateLogger("IdentitySeed");

        try
        {
            var roles = scope.ServiceProvider
                .GetRequiredService<RoleManager<IdentityRole>>();
            var users = scope.ServiceProvider
                .GetRequiredService<UserManager<IdentityUser>>();

            // 1. Roles: se crean siempre (desarrollo e IIS) si no existen
            foreach (var name in RolesApp.Lista)
            {
                if (!await roles.RoleExistsAsync(name))
                {
                    var r = await roles.CreateAsync(new IdentityRole(name));
                    if (!r.Succeeded)
                        throw new Exception(string.Join("; ",
                            r.Errors.Select(e => e.Description)));
                }
            }

            // 2. Usuarios de prueba: solo en desarrollo y solo si están en User Secrets
            if (!env.IsDevelopment()) return;

            // Administrador inicial (se conserva la configuración anterior)
            await CrearUsuarioAsync(users, logger,
                settings["BootstrapAdmin:Email"],
                settings["BootstrapAdmin:Password"],
                RolesApp.Administrador);

            // Un usuario por rol, definido en la sección "UsuariosPrueba"
            foreach (var item in settings.GetSection("UsuariosPrueba").GetChildren())
            {
                await CrearUsuarioAsync(users, logger,
                    item["Email"], item["Password"], item["Rol"]);
            }
        }
        catch (Exception ex)
        {
            // No se detiene la aplicación: el error queda registrado en el log
            logger.LogError(ex, "Error al inicializar roles y usuarios de prueba.");
        }
    }

    private static async Task CrearUsuarioAsync(
        UserManager<IdentityUser> users, ILogger logger,
        string? email, string? password, string? rol)
    {
        if (string.IsNullOrWhiteSpace(email) ||
            string.IsNullOrWhiteSpace(password) ||
            string.IsNullOrWhiteSpace(rol) ||
            !RolesApp.Lista.Contains(rol))
            return;

        var user = await users.FindByEmailAsync(email);
        if (user is null)
        {
            user = new IdentityUser
            {
                UserName = email,
                Email = email,
                EmailConfirmed = true // Solo para usuarios de prueba del laboratorio
            };
            var created = await users.CreateAsync(user, password);
            if (!created.Succeeded)
            {
                logger.LogWarning("No se pudo crear {Email}: {Errores}", email,
                    string.Join("; ", created.Errors.Select(e => e.Description)));
                return;
            }
        }

        if (!await users.IsInRoleAsync(user, rol))
            await users.AddToRoleAsync(user, rol);
    }
}
