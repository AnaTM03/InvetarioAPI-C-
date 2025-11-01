using InventarioAPI.DTOs;

namespace InventarioAPI.Services.Usuarios
{
    public interface IUsuarioServices
    {
        Task<int> PostUsuario(UsuarioRecuest usuario);
        Task<List<UsuarioResponse>> GetUsuarios();

        Task<UsuarioResponse> GetUsuario(int Id);
        Task<int> PutUsuario(int Id, UsuarioRecuest usuario);
        Task<int> DeleteUsuario(int Id);

        Task<UsuarioResponse> Login(UsuarioRecuest usuario);
    }
}
