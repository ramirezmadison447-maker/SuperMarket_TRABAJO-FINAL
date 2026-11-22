using Microsoft.AspNetCore.Mvc;

namespace SuperMarket.Controllers
{
    public class CuentaController : Controller
    {
        [HttpGet]
        public IActionResult Login()
        {
            return View();
        }

        [HttpPost]
        public IActionResult Login(string Usuario, string Password )
        {
            return Content("Llego: " + Usuario);
        }
    }
}
