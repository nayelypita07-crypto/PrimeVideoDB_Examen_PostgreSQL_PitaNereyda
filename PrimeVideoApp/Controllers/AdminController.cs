using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using PrimeVideoApp.Data;
using PrimeVideoApp.Models;

namespace PrimeVideoApp.Controllers;

[Authorize(Roles = "Administrador")]
public class AdminController : Controller
{
    private readonly UserManager<ApplicationUser> _userManager;
    private readonly RoleManager<IdentityRole> _roleManager;

    public AdminController(UserManager<ApplicationUser> userManager,
                           RoleManager<IdentityRole> roleManager)
    {
        _userManager = userManager;
        _roleManager = roleManager;
    }

    public async Task<IActionResult> Usuarios()
    {
        var usuarios = await _userManager.Users.ToListAsync();
        var modelo = new List<UsuarioRolViewModel>();

        foreach (var user in usuarios)
        {
            var roles = await _userManager.GetRolesAsync(user);
            modelo.Add(new UsuarioRolViewModel
            {
                UserId = user.Id,
                Email = user.Email ?? "",
                UserName = user.UserName ?? "",
                Roles = roles.ToList()
            });
        }

        return View(modelo);
    }

    public async Task<IActionResult> AsignarRol(string userId)
    {
        var user = await _userManager.FindByIdAsync(userId);
        if (user == null) return NotFound();

        var rolesDisponibles = await _roleManager.Roles.Select(r => r.Name!).ToListAsync();
        var rolesActuales = await _userManager.GetRolesAsync(user);

        return View(new AsignarRolViewModel
        {
            UserId = userId,
            Email = user.Email ?? "",
            RolesDisponibles = rolesDisponibles,
            RolesActuales = rolesActuales.ToList()
        });
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> AsignarRol(string userId, string rol, bool asignar)
    {
        var user = await _userManager.FindByIdAsync(userId);
        if (user == null) return NotFound();

        if (asignar)
        {
            if (!await _userManager.IsInRoleAsync(user, rol))
                await _userManager.AddToRoleAsync(user, rol);
        }
        else
        {
            if (await _userManager.IsInRoleAsync(user, rol))
                await _userManager.RemoveFromRoleAsync(user, rol);
        }

        TempData["Mensaje"] = $"Rol '{rol}' actualizado para {user.Email}.";
        return RedirectToAction(nameof(Usuarios));
    }
}
