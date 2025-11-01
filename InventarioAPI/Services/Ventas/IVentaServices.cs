using InventarioAPI.DTOs;

namespace InventarioAPI.Services.Ventas
{
    public interface IVentaServices
    {
        Task<int> PostVenta(VentaRequest venta);
        Task<List<VentaResponse>> GetVentas();

        Task<VentaResponse> GetVenta(int Id);
        Task<int> PutVenta(int Id, VentaRequest venta);
        Task<int> DeleteVenta(int Id);
    }
}
