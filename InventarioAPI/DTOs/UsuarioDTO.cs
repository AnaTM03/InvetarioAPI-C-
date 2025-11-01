using InventarioAPI.Models;

namespace InventarioAPI.DTOs
{
    public class UsuarioResponse
    {
        public int Id { get; set; }

        public int? RolId { get; set; }

        public string? Nombre { get; set; }

        public string? Correo { get; set; }

        public string? Contrasenia { get; set; }

        public DateOnly? FechaCreacion { get; set; }

        public virtual RolResponse Rol { get; set; }
    }

    public class UsuarioRecuest
    {
        //public int Id { get; set; }

        public int? RolId { get; set; }

        public string? Nombre { get; set; }

        public string? Correo { get; set; }

        public string? Contrasenia { get; set; }

        public DateOnly? FechaCreacion { get; set; }
    }
}
