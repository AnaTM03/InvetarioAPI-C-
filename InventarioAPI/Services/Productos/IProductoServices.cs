using InventarioAPI.DTOs;

namespace InventarioAPI.Services.Productos
{
    public interface IProductoServices
    {
        Task<int> PostProducto(ProductoRequest producto);
        Task<List<ProductoResponse>> GetProductos();

        Task<ProductoResponse> GetProducto(int Id);
        Task<int> PutProducto(int Id, ProductoRequest producto);
        Task<int> DeleteProducto(int Id);
    }
}
