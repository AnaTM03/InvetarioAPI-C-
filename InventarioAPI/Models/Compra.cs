using System;
using System.Collections.Generic;

namespace InventarioAPI.Models;

public partial class Compra
{
    public int Id { get; set; }

    public int? UsuarioId { get; set; }

    public int? ProveedorId { get; set; }

    public int? ProductoId { get; set; }

    public decimal? Cantidad { get; set; }

    public decimal? Precio { get; set; }

    public decimal? Subtotal { get; set; }

    public decimal? Total { get; set; }

    public virtual Producto? Producto { get; set; }

    public virtual Proveedor? Proveedor { get; set; }

    public virtual Usuario? Usuario { get; set; }
}
