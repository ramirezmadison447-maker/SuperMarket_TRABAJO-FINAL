using Microsoft.EntityFrameworkCore;

namespace SuperMarket.Models
{
    public class Articulo
    {
        public int Id { get; set; }

        public string Nombre { get; set; } = "";

        [Precision(18, 2)]
        public decimal Precio { get; set; }

        public int Stock { get; set; }

        public DateOnly FechaIngreso { get; set; }

        public int CategoriaId { get; set; }

        public Categoria? Categoria { get; set; }
    }
}
