namespace NorthwindWeb.Models.ViewModels;

// Fila del listado de usuarios
public class UsuarioRolesViewModel
{
    public string Id { get; set; } = string.Empty;
    public string Email { get; set; } = string.Empty;
    public bool EmailConfirmado { get; set; }
    public IList<string> Roles { get; set; } = new List<string>();
}

// Pantalla para asignar y retirar roles de un usuario
public class GestionRolesViewModel
{
    public string UserId { get; set; } = string.Empty;
    public string Email { get; set; } = string.Empty;
    public bool EsUsuarioActual { get; set; }
    public List<RolAsignableViewModel> Roles { get; set; } = new();
}

public class RolAsignableViewModel
{
    public string Nombre { get; set; } = string.Empty;
    public bool Asignado { get; set; }
}
