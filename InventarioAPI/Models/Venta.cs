using System;
using System.Collections.Generic;

namespace InventarioAPI.Models;

public partial class Venta
{
    public int Id { get; set; }

    public int? ProductoId { get; set; }

    public int? UsuarioId { get; set; }

    public int? ClienteId { get; set; }

    public decimal? PrecioUnitario { get; set; }

    public decimal? Subtotal { get; set; }

    public decimal? Total { get; set; }

    public DateOnly? FechaVenta { get; set; }

    public virtual Cliente? Cliente { get; set; }

    public virtual Producto? Producto { get; set; }

    public virtual Usuario? Usuario { get; set; }
}
