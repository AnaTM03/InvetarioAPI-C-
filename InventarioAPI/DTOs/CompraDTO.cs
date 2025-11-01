namespace InventarioAPI.DTOs
{
    public class CompraResponse
    {
        public int Id { get; set; }

        public int? UsuarioId { get; set; }

        public int? ProveedorId { get; set; }

        public int? ProductoId { get; set; }

        public decimal? Cantidad { get; set; }

        public decimal? Precio { get; set; }

        public decimal? Subtotal { get; set; }

        public decimal? Total { get; set; }
    }

    public class CompraRequest
    {
        public int Id { get; set; }

        public int? UsuarioId { get; set; }

        public int? ProveedorId { get; set; }

        public int? ProductoId { get; set; }

        public decimal? Cantidad { get; set; }

        public decimal? Precio { get; set; }

        public decimal? Subtotal { get; set; }

        public decimal? Total { get; set; }
    }
}
