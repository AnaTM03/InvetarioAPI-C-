using InventarioAPI.DTOs;

namespace InventarioAPI.Services.Clientes
{
    public interface IClienteServices
    {
        Task<int> PostCliente(ClienteRequest cliente);
        Task<List<ClienteResponse>> GetClientes();

        Task<ClienteResponse> GetCliente(int Id);
        Task<int> PutCliente(int Id, ClienteRequest cliente);
        Task<int> DeleteCliente(int Id);
    }
}
