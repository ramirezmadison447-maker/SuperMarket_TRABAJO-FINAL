using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using SuperMarket.Data;
using SuperMarket.Models;

namespace SuperMarket.Controllers
{
    [Authorize]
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

    }
}

