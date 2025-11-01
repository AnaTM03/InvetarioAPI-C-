namespace InventarioAPI.DTOs
{
    public class VentaResponse
    {
        public int Id { get; set; }

        public int? ProductoId { get; set; }

        public int? UsuarioId { get; set; }

        public int? ClienteId { get; set; }

        public decimal? PrecioUnitario { get; set; }

        public decimal? Subtotal { get; set; }

        public decimal? Total { get; set; }

        public DateOnly? FechaVenta { get; set; }
    }

    public class VentaRequest
    {
        public int Id { get; set; }

        public int? ProductoId { get; set; }

        public int? UsuarioId { get; set; }

        public int? ClienteId { get; set; }

        public decimal? PrecioUnitario { get; set; }

        public decimal? Subtotal { get; set; }

        public decimal? Total { get; set; }

        public DateOnly? FechaVenta { get; set; }
    }
}
