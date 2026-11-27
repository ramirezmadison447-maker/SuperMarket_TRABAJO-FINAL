using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using SuperMarket.Data;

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
                .OrderBy(c => c.Id)
                .Include(c => c.Categoria)
                .ToList();

            ViewBag.TotalCategorias = _db.Categorias.Count();

            return View(lista);
        }

    }
}

