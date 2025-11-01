using AutoMapper;
using InventarioAPI.DTOs;
using InventarioAPI.Models;
using Microsoft.EntityFrameworkCore;

namespace InventarioAPI.Services.Productos
{
    public class ProductoServices : IProductoServices
    {
        private readonly InventarioApiContext _db;
        private readonly IMapper _mapper;

        public ProductoServices(InventarioApiContext db, IMapper mapper)
        {
            _db = db;
            _mapper = mapper;
        }

        public async Task<int> DeleteProducto(int Id)
        {
            var producto = await _db.Productos.FindAsync(Id);
            if (producto == null)

                return -1;

            _db.Productos.Remove(producto);

            return await _db.SaveChangesAsync();
        }

        public  async Task<ProductoResponse> GetProducto(int Id)
        {
            var producto = await _db.Productos.FindAsync(Id);
            var productoResponse = _mapper.Map<Producto, ProductoResponse>(producto);
            return productoResponse;
        }

        public async Task<List<ProductoResponse>> GetProductos()
        {
            var productos = await _db.Productos.ToListAsync();
            var productoList = _mapper.Map<List<Producto>, List<ProductoResponse>>(productos);

            return productoList;
        }

        public async Task<int> PostProducto(ProductoRequest producto)
        {
            var entity = _mapper.Map<ProductoRequest, Producto>(producto);

            await _db.Productos.AddAsync(entity);

            return await _db.SaveChangesAsync();
        }

        public async Task<int> PutProducto(int Id, ProductoRequest producto)
        {
            var entity = await _db.Productos.FindAsync(Id);
            if (entity == null)
                return -1;

            entity.CategoriaId = producto.CategoriaId;
            entity.NombreProducto = producto.NombreProducto;
            entity.Descripcion = producto.Descripcion;
            entity.Precio = producto.Precio;
            entity.StockActual = producto.StockActual;
            entity.StockMinimo = producto.StockMinimo;
            entity.FechaHora = producto.FechaHora;

            _db.Productos.Update(entity);

            return await _db.SaveChangesAsync();
        }
    }
}
