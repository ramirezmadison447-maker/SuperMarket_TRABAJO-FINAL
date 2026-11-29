using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using SuperMarket.Data;

namespace SuperMarket.Controllers
{
    [Authorize(Roles = "Cajero")]
    public class VentasController : Controller
    {
        private readonly SuperMarketContext _db;

        public VentasController(SuperMarketContext db)
        {
            _db = db;
        }

        [HttpGet]
        public IActionResult Index()
        {
            var lista = _db.Articulos
               .OrderBy(a => a.Id)
               .Include(a => a.Categoria)
               .ToList();

            var nueva = _db.Categorias.OrderBy(c => c.Nombre).ToList();

            ViewBag.Categorias = nueva; 

            return View(lista);
        }

      

    }
}
