using System;
using System.Collections.Generic;

namespace InventarioAPI.Models;

public partial class Producto
{
    public int Id { get; set; }

    public int? CategoriaId { get; set; }

    public string? NombreProducto { get; set; }

    public string? Descripcion { get; set; }

    public decimal? Precio { get; set; }

    public int? StockActual { get; set; }

    public int? StockMinimo { get; set; }

    public DateOnly? FechaHora { get; set; }

    public virtual Categoria? Categoria { get; set; }

    public virtual ICollection<Compra> Compras { get; set; } = new List<Compra>();

    public virtual ICollection<Venta> Venta { get; set; } = new List<Venta>();
}
