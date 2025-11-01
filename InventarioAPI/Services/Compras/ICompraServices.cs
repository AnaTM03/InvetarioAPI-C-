using InventarioAPI.DTOs;

namespace InventarioAPI.Services.Compras
{
    public interface ICompraServices
    {
        Task<int> PostCompra(CompraRequest compra);
        Task<List<CompraResponse>> GetCompras();

        Task<CompraResponse> GetCompra(int Id);
        Task<int> PutCompra(int Id, CompraRequest compra);
        Task<int> DeleteCompra(int Id);
    }
}
