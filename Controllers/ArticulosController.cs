using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using SuperMarket.Data;
using SuperMarket.Models;

namespace SuperMarket.Controllers
{
    [Authorize(Roles = "Admin")]
    public class ArticulosController : Controller
    {
        private readonly SuperMarketContext _db;

        public ArticulosController (SuperMarketContext db)
        {
            _db = db;
        }

        public IActionResult Index()
        {

            var lista = _db.Articulos
                .OrderBy(a => a.Id)
                .Include(a => a.Categoria)
                .ToList();

            ViewBag.TotalCategorias = _db.Categorias.Count();

            return View(lista);

            
        }

        [HttpGet]
        public IActionResult Crear()
        {
             var nueva =_db.Categorias.OrderBy(c => c.Nombre).ToList();

            ViewBag.Categorias = nueva;

            return View();
        }

        [HttpPost]
        [ValidateAntiForgeryToken]

        public IActionResult Crear(Articulo articulo)
        {
            if(string.IsNullOrWhiteSpace(articulo.Nombre))
            {
                ViewBag.Error = "El nombre es obligatorio";
                ViewBag.Categorias = _db.Categorias.OrderBy(c => c.Nombre).ToList();
                return View(articulo);
            }

            if(articulo.Stock < 0)
            {
                ViewBag.Error = "El stock no puede ser negativo";
                ViewBag.Categorias = _db.Categorias.OrderBy(c => c.Nombre).ToList();
                return View(articulo);
            }

            if(articulo.Precio <= 0)
            {
                ViewBag.Error = "El precio no puede ser 0 o negativo";
                ViewBag.Categorias = _db.Categorias.OrderBy(c => c.Nombre).ToList();
                return View(articulo);
            }

            if(!_db.Categorias.Any(c => c.Id == articulo.CategoriaId))
            {
                ViewBag.Error = "Selecciona una categoria valida de la lista";
                ViewBag.Categorias = _db.Categorias.OrderBy(c => c.Nombre).ToList();
                return View(articulo);
            }

            _db.Articulos.Add(articulo);
            _db.SaveChanges();
            return RedirectToAction("Index");
        }
    }
}

