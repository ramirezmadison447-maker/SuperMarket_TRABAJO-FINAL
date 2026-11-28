using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using SuperMarket.Data;
using SuperMarket.Models;

namespace SuperMarket.Controllers
{

    

    
    [Authorize]
    public class ReportesController : Controller
    {

        private readonly SuperMarketContext _db;

        public ReportesController (SuperMarketContext db)
        {
            _db = db;
        }

        public IActionResult Index ()
        {
            var resultado = _db.Articulos
                .GroupBy(a => a.Categoria.Nombre)
                .Select(g => new CategoriaTotal { Categoria  = g.Key, Total = g.Count()})
                .OrderByDescending(x => x.Total)
                .ToList();

            ViewBag.PorCategoria = resultado;

            var stockBajo = _db.Articulos
                .Where(e => e.Stock < ReglasInventario.StockBajo)
                .Include(e => e.Categoria)
                .OrderBy(e => e.Stock)
                .ToList();
            ViewBag.StockBajo = stockBajo;


            var categorias = _db.Categorias.OrderBy(c => c.Nombre).ToList();

            ViewBag.Categorias = categorias;

            return View();
        }
    }

    


}
