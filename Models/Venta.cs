using Microsoft.EntityFrameworkCore;
using System.ComponentModel.DataAnnotations;

namespace SuperMarket.Models
{
    public class Venta
    {
        public int Id { get; set; }

        public DateTime Fecha { get; set; }

        [Precision(18,2)]
        public decimal Total { get; set; }

        [MaxLength(20)]
        public string MetodoDePago { get; set; } = "";

        [MaxLength(50)]
        public string Cajero { get; set; } = "";
        public List<DetalleVenta> Detalles { get; set; } = new();

        [Precision(18,2)]
        public decimal SubTotal { get; set; }

        [Precision(18,2)]
        public decimal Itbis { get; set; }

        [Precision(18, 2)]
        public decimal? MontoRecibido { get; set; }

        [Precision(18,2)]
        public decimal Comision { get; set; }

        [Precision(18, 2)]
        public decimal? Devuelta { get; set; }

       

    }
}
