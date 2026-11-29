using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http.Features;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using SuperMarket.Data;
using SuperMarket.Models;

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

        [HttpPost]
        [ValidateAntiForgeryToken]

        public IActionResult Facturar([FromBody] FacturarRequest pedido )
        {
            if(pedido.Items.Count() == 0)
            {
                return Json(new { ok = false, error = "No hay productos, no se puede realizar la compra" });
            }

            if(pedido.MetodoPago != "Efectivo" && pedido.MetodoPago != "Tarjeta")
            {
                return Json(new { ok = false, error = "No tiene seleccionado metodo de pago" });
            }

            if(pedido.Items.Any(c => c.Cantidad <= 0))
            {
                return Json(new { ok = false, error = "Cantidad Invalida" });
            }
            

            var ids = pedido.Items.Select(i => i.ArticuloId).Distinct().ToList();

            var articulos = _db.Articulos.Where(c => ids.Contains(c.Id)).ToList();

            if(articulos.Count != ids.Count)
            {
                return Json(new { ok = false, error = "Este articulo no existe" });
            }

            decimal subtotal = 0;

            List<DetalleVenta> detalle = new List<DetalleVenta>();

            foreach(var linea in pedido.Items)
            {
                var articulo = _db.Articulos.Find(linea.ArticuloId);

                if(articulo == null || articulo.Stock < linea.Cantidad)
                {
                    return Json(new { ok = false, error = "Sin Stock" });
                }

                subtotal += articulo.Precio * linea.Cantidad;

                detalle.Add(new DetalleVenta { PrecioUnitario = articulo.Precio, Importe = articulo.Precio * linea.Cantidad, ArticuloId = linea.ArticuloId, Cantidad = linea.Cantidad });

                articulo.Stock -= linea.Cantidad;
            }


            decimal itbis = Math.Round(subtotal * 0.18m, 2, MidpointRounding.AwayFromZero);

            decimal comision = pedido.MetodoPago == "Tarjeta" ? Math.Round((subtotal + itbis) * 0.03m, 2, MidpointRounding.AwayFromZero) : 0;

            decimal total = subtotal + itbis + comision;

            if(pedido.MetodoPago == "Efectivo" && (pedido.MontoRecibido == null || pedido.MontoRecibido < total))
            {
                return Json(new { ok = false, error = "Monto insuficiente" });
            }

            decimal? cambio = pedido.MetodoPago == "Efectivo" ? pedido.MontoRecibido - total : null;

            var venta = new Venta
            {
                SubTotal = subtotal,

                Itbis = itbis,

                Comision = comision,

                Total = total,

                MontoRecibido = pedido.MontoRecibido,

                 Devuelta = cambio,

                MetodoDePago = pedido.MetodoPago,

                Cajero = User.Identity?.Name ?? "",

                Detalles = detalle
            };

            _db.Ventas.Add(venta);
            _db.SaveChanges();

            return Json(new { ok = true, ventaId = venta.Id });
        }

        [HttpGet]
        public IActionResult Factura(int id)
        {
            var venta = _db.Ventas
                .Include(a => a.Detalles)
                .ThenInclude(d => d.Articulo)
                .FirstOrDefault(p => p.Id == id);

            if (venta == null) return NotFound();
            return View(venta);
        }
    }
}
