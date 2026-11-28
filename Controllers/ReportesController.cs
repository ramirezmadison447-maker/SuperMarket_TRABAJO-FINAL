using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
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
                .Select(g => new { Categoria = g.Key, Total = g.Count() })
                .ToList();

            return Json(resultado);
        }
    }

    


}
