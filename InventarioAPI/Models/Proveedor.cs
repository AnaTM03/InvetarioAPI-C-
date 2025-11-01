using System;
using System.Collections.Generic;

namespace InventarioAPI.Models;

public partial class Proveedor
{
    public int Id { get; set; }

    public string? NombreProveedor { get; set; }

    public string? Representante { get; set; }

    public string? Telefono { get; set; }

    public string? Correo { get; set; }

    public virtual ICollection<Compra> Compras { get; set; } = new List<Compra>();
}
