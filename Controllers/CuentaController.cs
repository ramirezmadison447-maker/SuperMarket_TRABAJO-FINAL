using Microsoft.AspNetCore.Mvc;

namespace SuperMarket.Controllers
{
    public class CuentaController : Controller
    {
        public IActionResult Login()
        {
            return View();
        }
    }
}
