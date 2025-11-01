namespace InventarioAPI.DTOs
{
    public class CategoriaResponse
    {
        public int Id { get; set; }

        public string? NombreCategoria { get; set; }
    }

    public class CategoriaRequest
    {
        public int Id { get; set; }

        public string? NombreCategoria { get; set; }
    }
}
