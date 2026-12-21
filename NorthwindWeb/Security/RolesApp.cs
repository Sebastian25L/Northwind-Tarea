namespace NorthwindWeb.Security;

/// <summary>
/// Nombres de los roles del sistema y combinaciones usadas en [Authorize].
/// Se definen como constantes para evitar errores de escritura.
/// </summary>
public static class RolesApp
{
    public const string Administrador = "Administrador";
    public const string Vendedor = "Vendedor";
    public const string Cliente = "Cliente";
    public const string Consulta = "Consulta";

    // Cualquier rol del sistema (catálogo de productos y categorías)
    public const string Todos = Administrador + "," + Vendedor + "," + Cliente + "," + Consulta;

    // Roles que pueden visualizar información comercial (clientes, pedidos, proveedores)
    public const string LecturaComercial = Administrador + "," + Vendedor + "," + Consulta;

    // Roles que pueden registrar y modificar información comercial
    public const string GestionComercial = Administrador + "," + Vendedor;

    // Lista blanca de roles que se pueden asignar desde el panel
    public static readonly string[] Lista = { Administrador, Vendedor, Cliente, Consulta };
}
