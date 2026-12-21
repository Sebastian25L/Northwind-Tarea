using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using NorthwindWeb.Models.ViewModels;
using NorthwindWeb.Security;

namespace NorthwindWeb.Controllers;

// Todo el controlador (GET y POST) es exclusivo del Administrador
[Authorize(Roles = RolesApp.Administrador)]
public class UsuariosController : Controller
{
    private readonly UserManager<IdentityUser> _userManager;
    private readonly RoleManager<IdentityRole> _roleManager;
    private readonly SignInManager<IdentityUser> _signInManager;

    public UsuariosController(
        UserManager<IdentityUser> userManager,
        RoleManager<IdentityRole> roleManager,
        SignInManager<IdentityUser> signInManager)
    {
        _userManager = userManager;
        _roleManager = roleManager;
        _signInManager = signInManager;
    }

    // GET: Usuarios
    public async Task<IActionResult> Index()
    {
        var lista = new List<UsuarioRolesViewModel>();
        var usuarios = _userManager.Users.OrderBy(u => u.Email).ToList();

        foreach (var u in usuarios)
        {
            lista.Add(new UsuarioRolesViewModel
            {
                Id = u.Id,
                Email = u.Email ?? u.UserName ?? "",
                EmailConfirmado = u.EmailConfirmed,
                Roles = await _userManager.GetRolesAsync(u)
            });
        }
        return View(lista);
    }

    // GET: Usuarios/Roles/{id}
    public async Task<IActionResult> Roles(string id)
    {
        var user = await _userManager.FindByIdAsync(id);
        if (user == null) return NotFound();

        var actuales = await _userManager.GetRolesAsync(user);
        var model = new GestionRolesViewModel
        {
            UserId = user.Id,
            Email = user.Email ?? user.UserName ?? "",
            EsUsuarioActual = user.Id == _userManager.GetUserId(User),
            Roles = RolesApp.Lista
                .Select(r => new RolAsignableViewModel
                {
                    Nombre = r,
                    Asignado = actuales.Contains(r)
                }).ToList()
        };
        return View(model);
    }

    // POST: Usuarios/AsignarRol
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> AsignarRol(string id, string rol)
    {
        if (!RolValido(rol)) return BadRequest();

        var user = await _userManager.FindByIdAsync(id);
        if (user == null) return NotFound();

        if (!await _roleManager.RoleExistsAsync(rol))
        {
            TempData["Error"] = $"El rol {rol} no existe.";
            return RedirectToAction(nameof(Roles), new { id });
        }

        if (!await _userManager.IsInRoleAsync(user, rol))
        {
            var r = await _userManager.AddToRoleAsync(user, rol);
            if (!r.Succeeded)
            {
                TempData["Error"] = string.Join("; ", r.Errors.Select(e => e.Description));
                return RedirectToAction(nameof(Roles), new { id });
            }
            await ActualizarSesionAsync(user);
        }

        TempData["Mensaje"] = $"Rol {rol} asignado a {user.Email}.";
        return RedirectToAction(nameof(Roles), new { id });
    }

    // POST: Usuarios/RetirarRol
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> RetirarRol(string id, string rol)
    {
        if (!RolValido(rol)) return BadRequest();

        var user = await _userManager.FindByIdAsync(id);
        if (user == null) return NotFound();

        if (rol == RolesApp.Administrador)
        {
            // El administrador no puede quitarse su propio rol
            if (user.Id == _userManager.GetUserId(User))
            {
                TempData["Error"] = "No puede retirarse a sí mismo el rol Administrador.";
                return RedirectToAction(nameof(Roles), new { id });
            }

            // Siempre debe existir al menos un administrador
            var admins = await _userManager.GetUsersInRoleAsync(RolesApp.Administrador);
            if (admins.Count <= 1)
            {
                TempData["Error"] = "Debe existir al menos un Administrador en el sistema.";
                return RedirectToAction(nameof(Roles), new { id });
            }
        }

        if (await _userManager.IsInRoleAsync(user, rol))
        {
            var r = await _userManager.RemoveFromRoleAsync(user, rol);
            if (!r.Succeeded)
            {
                TempData["Error"] = string.Join("; ", r.Errors.Select(e => e.Description));
                return RedirectToAction(nameof(Roles), new { id });
            }
            await ActualizarSesionAsync(user);
        }

        TempData["Mensaje"] = $"Rol {rol} retirado de {user.Email}.";
        return RedirectToAction(nameof(Roles), new { id });
    }

    private static bool RolValido(string rol) =>
        !string.IsNullOrWhiteSpace(rol) && RolesApp.Lista.Contains(rol);

    // Cambia el SecurityStamp para invalidar la cookie anterior del usuario.
    // Si el usuario modificado es el mismo administrador, se renueva su cookie.
    private async Task ActualizarSesionAsync(IdentityUser user)
    {
        await _userManager.UpdateSecurityStampAsync(user);
        if (user.Id == _userManager.GetUserId(User))
            await _signInManager.RefreshSignInAsync(user);
    }
}
