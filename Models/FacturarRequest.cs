namespace SuperMarket.Models
{
    public class FacturarRequest
    {
        public string MetodoPago { get; set; } = "";

        public decimal? MontoRecibido { get; set; }

        public List<ItemVentaDto> Items { get; set; } = new();
    }
}
