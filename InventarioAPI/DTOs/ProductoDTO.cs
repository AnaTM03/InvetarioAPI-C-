namespace InventarioAPI.DTOs
{
    public class ProductoResponse
    {
        public int Id { get; set; }

        public int? CategoriaId { get; set; }

        public string? NombreProducto { get; set; }

        public string? Descripcion { get; set; }

        public decimal? Precio { get; set; }

        public int? StockActual { get; set; }

        public int? StockMinimo { get; set; }

        public DateOnly? FechaHora { get; set; }
    }

    public class ProductoRequest
    {
        public int Id { get; set; }

        public int? CategoriaId { get; set; }

        public string? NombreProducto { get; set; }

        public string? Descripcion { get; set; }

        public decimal? Precio { get; set; }

        public int? StockActual { get; set; }

        public int? StockMinimo { get; set; }

        public DateOnly? FechaHora { get; set; }
    }
}
