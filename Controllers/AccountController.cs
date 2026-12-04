using System.Security.Claims;
using AgendaFacil.Data;
using AgendaFacil.Models;
using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Authentication.Cookies;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;

namespace AgendaFacil.Controllers;

public class AccountController : Controller
{
    private readonly AppDbContext _db;

    public AccountController(AppDbContext db)
    {
        _db = db;
    }

    [HttpGet]
    public IActionResult Login() => View();

    [HttpPost]
    public async Task<IActionResult> Login(string? usuario, string? clave)
    {
        var user = _db.Usuarios.FirstOrDefault(u => u.NombreUsuario == usuario);
        var hasher = new PasswordHasher<Usuario>();

        // Credenciales incorrectas mensaje de error y no entra
        if (user == null ||
            hasher.VerifyHashedPassword(user, user.ClaveHash, clave ?? "") == PasswordVerificationResult.Failed)
        {
            ViewBag.Error = "Usuario o contraseña incorrectos";
            return View();
        }

        // Credenciales correctas crea la sesión
        var claims = new List<Claim>
        {
            new Claim(ClaimTypes.Name, user.NombreUsuario),
            new Claim(ClaimTypes.Role, user.Rol)
        };
        var identity = new ClaimsIdentity(claims, CookieAuthenticationDefaults.AuthenticationScheme);
        await HttpContext.SignInAsync(CookieAuthenticationDefaults.AuthenticationScheme, new ClaimsPrincipal(identity));

        return RedirectToAction("Index", "Home");
    }

    [HttpPost]
    public async Task<IActionResult> Logout()
    {
        await HttpContext.SignOutAsync(CookieAuthenticationDefaults.AuthenticationScheme);
        return RedirectToAction("Login");
    }
}