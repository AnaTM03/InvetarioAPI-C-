using System;
using System.Collections.Generic;

namespace InventarioAPI.Models;

public partial class Cliente
{
    public int Id { get; set; }

    public string? NombreCliente { get; set; }

    public string? Correo { get; set; }

    public string? Telefono { get; set; }

    public string? Direccion { get; set; }

    public virtual ICollection<Venta> Venta { get; set; } = new List<Venta>();
}
