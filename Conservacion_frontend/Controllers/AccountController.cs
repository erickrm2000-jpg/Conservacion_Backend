using System.Security.Claims;
using Conservacion_frontend.Models;
using Conservacion_frontend.Services;
using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace Conservacion_frontend.Controllers;

public sealed class AccountController(IConservationService service) : Controller
{
    [AllowAnonymous, HttpGet]
    public IActionResult Login(string? returnUrl = null, bool expirada = false, bool apiNoDisponible = false)
    {
        if (expirada)
            ModelState.AddModelError(string.Empty, "Tu sesión expiró. Iniciá sesión de nuevo.");

        if (apiNoDisponible)
            ModelState.AddModelError(string.Empty, "No se pudo iniciar sesión. Verificá que la API esté ejecutándose y conectada a SQL Server.");

        return View(new LoginViewModel { ReturnUrl = returnUrl });
    }

    [AllowAnonymous, HttpPost]
    public async Task<IActionResult> Login(LoginViewModel model)
    {
        if (!ModelState.IsValid)
            return View(model);

        var resultado = await service.LoginAsync(model.Usuario, model.Contrasena);
        if (resultado is null)
        {
            ModelState.AddModelError(string.Empty, "Usuario o contraseña incorrectos.");
            return View(model);
        }

        var claims = new[]
        {
            new Claim(ClaimTypes.Name, resultado.NombreUsuario),
            new Claim(ClaimTypes.Role, resultado.Rol),
            new Claim(ClaimTypes.GivenName, resultado.NombreCompleto)
        };
        var identidad = new ClaimsIdentity(claims, "Cookies");
        await HttpContext.SignInAsync(new ClaimsPrincipal(identidad), new AuthenticationProperties
        {
            ExpiresUtc = new DateTimeOffset(resultado.Expiracion.ToUniversalTime()),
            AllowRefresh = false
        });

        if (Url.IsLocalUrl(model.ReturnUrl))
            return LocalRedirect(model.ReturnUrl);

        return RedirectToAction("Index", "Home");
    }

    [HttpPost]
    public async Task<IActionResult> Logout()
    {
        service.Logout();
        await HttpContext.SignOutAsync();
        return RedirectToAction(nameof(Login));
    }

    [AllowAnonymous, HttpGet]
    public IActionResult AccessDenied()
    {
        Response.StatusCode = StatusCodes.Status403Forbidden;
        return View();
    }
}
