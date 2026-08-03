using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Authentication.Cookies;
using Microsoft.AspNetCore.Mvc;
using Sistema_de_Gestión_de_Productos.Models;
using System.Security.Claims;

namespace Sistema_de_Gestión_de_Productos.Controllers
{
    public class AccountController : Controller
    {
        [HttpGet]
        public IActionResult Login()
        {
            if (User.Identity?.IsAuthenticated == true)
            {
                return RedirectToAction("Index", "Home");
            }

            return View();
        }



        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Login(LoginViewModel modelo)
        {
            if (!ModelState.IsValid)
            {
                return View(modelo);
            }

            const string correoValido = "admin@productos.com";
            const string contrasenaValida = "Admin123*";

            if (modelo.Correo != correoValido ||
                modelo.Contrasena != contrasenaValida)
            {
                ModelState.AddModelError(
                    string.Empty,
                    "El correo o la contraseña son incorrectos."
                );

                return View(modelo);
            }

            var claims = new List<Claim>
            {
                new Claim(ClaimTypes.Name, modelo.Correo),
                new Claim(ClaimTypes.Email, modelo.Correo),
                new Claim(ClaimTypes.Role, "Administrador")
            };

            var identidad = new ClaimsIdentity(
                claims,
                CookieAuthenticationDefaults.AuthenticationScheme
            );

            var propiedades = new AuthenticationProperties
            {
                IsPersistent = false
            };

            await HttpContext.SignInAsync(
                CookieAuthenticationDefaults.AuthenticationScheme,
                new ClaimsPrincipal(identidad),
                propiedades
            );

            return RedirectToAction("Index", "Home");
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Logout()
        {
            await HttpContext.SignOutAsync(
                CookieAuthenticationDefaults.AuthenticationScheme
            );

            return RedirectToAction(nameof(Login));
        }

        public IActionResult AccesoDenegado()
        {
            return View();
        }
    }



}

