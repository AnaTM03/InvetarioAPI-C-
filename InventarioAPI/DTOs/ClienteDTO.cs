namespace InventarioAPI.DTOs
{
    public class ClienteResponse
    {
        public int Id { get; set; }

        public string? NombreCliente { get; set; }

        public string? Correo { get; set; }

        public string? Telefono { get; set; }

        public string? Direccion { get; set; }
    }

    public class ClienteRequest
    {
        public int Id { get; set; }

        public string? NombreCliente { get; set; }

        public string? Correo { get; set; }

        public string? Telefono { get; set; }

        public string? Direccion { get; set; }
    }
}
