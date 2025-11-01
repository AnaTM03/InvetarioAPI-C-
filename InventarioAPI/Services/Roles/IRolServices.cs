using InventarioAPI.DTOs;

namespace InventarioAPI.Services.Roles
{
    public interface IRolServices
    {
        Task<int> PostRol(RolRequest rol);
        Task<List<RolResponse>> GetRoles();

        Task<RolResponse> GetRol(int Id);
        Task<int> PutRol(int Id, RolRequest usuario);
        Task<int> DeleteRol(int Id);
    }
}
