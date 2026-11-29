using Microsoft.EntityFrameworkCore;

namespace SuperMarket.Models
{
    public class DetalleVenta
    {
        public int Id { get; set; }

        public int Cantidad { get; set; }

        [Precision(18,2)]
        public decimal Importe { get; set; }

        [Precision(18,2)]
        public decimal PrecioUnitario { get; set; }
        public Articulo? Articulo { get; set; }
        public int ArticuloId { get; set; }
        public Venta? Venta { get; set; }

        public int VentaId { get; set; }
    }
}
