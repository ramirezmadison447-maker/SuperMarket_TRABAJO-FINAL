using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using SuperMarket.Data;
using SuperMarket.Models;

namespace SuperMarket.Controllers
{
    [Authorize(Roles = "Admin")]
    public class UsuarioController : Controller
    {
        private SuperMarketContext _db;

        public UsuarioController(SuperMarketContext db)
        {
            _db = db;
        }

        [HttpGet]
        public IActionResult Index()
        {
            var lista = _db.Usuario.OrderBy(c => c.NombreUsuario).ToList();

            return View(lista);
        }

        [HttpGet]
        public IActionResult Crear()
        {
            return View();
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Crear(string nombreUsuario, string clave)
        {

            if (string.IsNullOrWhiteSpace(nombreUsuario))
            {
                ViewBag.Error = "Necesitas escribir un nombre de usuario";
                return View();
            }

            if(string.IsNullOrEmpty(clave) || clave.Length < 6)
            {
                ViewBag.Error = "La clave tiene que pasar al menos de 6 caracteres";
                return View();
            }

            if (_db.Usuario.Any(c => c.NombreUsuario == nombreUsuario))
            {
                ViewBag.Error = "Ese usuario ya existe";
                return View();
            }

            var usuario = new Usuarios { NombreUsuario = nombreUsuario, Rol = "Cajero" };
            var hasher = new PasswordHasher<Usuarios>();
            usuario.PasswordHash = hasher.HashPassword(usuario, clave);

            _db.Usuario.Add(usuario);
            _db.SaveChanges();
            return RedirectToAction("Index");
        }

    }
}
