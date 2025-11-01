using System;
using System.Collections.Generic;

namespace InventarioAPI.Models;

public partial class Usuario
{
    public int Id { get; set; }

    public int? RolId { get; set; }

    public string? Nombre { get; set; }

    public string? Correo { get; set; }

    public string? Contrasenia { get; set; }

    public DateOnly? FechaCreacion { get; set; }

    public virtual ICollection<Compra> Compras { get; set; } = new List<Compra>();

    public virtual Rol Rol { get; set; }

    public virtual ICollection<Venta> Venta { get; set; } = new List<Venta>();
}
