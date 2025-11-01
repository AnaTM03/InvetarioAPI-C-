namespace InventarioAPI.DTOs
{
    public class ProveedorResponse
    {
        public int Id { get; set; }

        public string? NombreProveedor { get; set; }

        public string? Representante { get; set; }

        public string? Telefono { get; set; }

        public string? Correo { get; set; }
    }

    public class ProveedorRequest
    {
        public int Id { get; set; }

        public string? NombreProveedor { get; set; }

        public string? Representante { get; set; }

        public string? Telefono { get; set; }

        public string? Correo { get; set; }
    }
}
