using InventarioAPI.DTOs;

namespace InventarioAPI.Services.Proveedores
{
    public interface IProveedorServices
    {
        Task<int> PostProveedor(ProveedorRequest proveedor);
        Task<List<ProveedorResponse>> GetProveedores();

        Task<ProveedorResponse> GetProveedor(int Id);
        Task<int> PutProveedor(int Id, ProveedorRequest proveedor);
        Task<int> DeleteProveedor(int Id);
    }
}
