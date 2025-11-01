using InventarioAPI.DTOs;

namespace InventarioAPI.Services.Categorias
{
    public interface ICategoriaServices
    {
        Task<int> PostCategoria(CategoriaRequest categoria);
        Task<List<CategoriaResponse>> GetCategorias();

        Task<CategoriaResponse> GetCategoria(int Id);
        Task<int> PutCategoria(int Id, CategoriaRequest categoria);
        Task<int> DeleteCategoria(int Id);
    }
}
