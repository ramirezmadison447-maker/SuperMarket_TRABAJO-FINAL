using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using SuperMarket.Data;
using SuperMarket.Models;
using System.Security.Claims;
using Microsoft.AspNetCore.Authentication.Cookies;
using Microsoft.AspNetCore.Authentication;

namespace SuperMarket.Controllers
{
    public class CuentaController : Controller
    {
        private readonly SuperMarketContext _db;

        public CuentaController (SuperMarketContext db)
        {
            _db = db;
        }

        [HttpGet]
        public IActionResult Login()
        {
            return View();
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Login(string usuario, string password )
        {
            var user = _db.Usuario.FirstOrDefault(c => c.NombreUsuario == usuario);
            

            if (user == null)
            {
                ViewData["Error"] = "Usuario o clave incorrecta";
                return View();
            }
       

            var hasher = new PasswordHasher<Usuarios>();
            var resultado = hasher.VerifyHashedPassword(user, user.PasswordHash, password);

            if (resultado == PasswordVerificationResult.Failed)
            {
                ViewData["Error"] = "Usuario o clave incorrecta";
                return View();
            }

            var claims = new List<Claim>
            {
                new Claim(ClaimTypes.Name, user.NombreUsuario),
                new Claim(ClaimTypes.Role, user.Rol)
            };

            var identidad = new ClaimsIdentity(claims, CookieAuthenticationDefaults.AuthenticationScheme);
            await HttpContext.SignInAsync(
                CookieAuthenticationDefaults.AuthenticationScheme,
                new ClaimsPrincipal(identidad));

            if(user.Rol == "Admin")
            { 
             return RedirectToAction("Index", "Articulos");
            }
            return RedirectToAction("Index", "Ventas");
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        
        public async Task<IActionResult> Logout()
        {

            await HttpContext.SignOutAsync(CookieAuthenticationDefaults.AuthenticationScheme);

            return RedirectToAction("Login");
        }

        [HttpGet]
        public IActionResult AccesoDenegado()
        {
            return View();
        }

    }
}
