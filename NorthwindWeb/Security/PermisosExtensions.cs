using System.Security.Claims;

namespace NorthwindWeb.Security;

/// <summary>
/// Métodos de apoyo para mostrar u ocultar opciones en las vistas.
/// La protección real está en los atributos [Authorize] de los controladores.
/// </summary>
public static class PermisosExtensions
{
    public static bool EsAdministrador(this ClaimsPrincipal user) =>
        user.IsInRole(RolesApp.Administrador);

    public static bool PuedeGestionar(this ClaimsPrincipal user) =>
        user.IsInRole(RolesApp.Administrador) ||
        user.IsInRole(RolesApp.Vendedor);

    public static bool PuedeVerComercial(this ClaimsPrincipal user) =>
        user.IsInRole(RolesApp.Administrador) ||
        user.IsInRole(RolesApp.Vendedor) ||
        user.IsInRole(RolesApp.Consulta);
}
