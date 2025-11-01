using AutoMapper;
using InventarioAPI.DTOs;
using InventarioAPI.Models;
using Microsoft.EntityFrameworkCore;

namespace InventarioAPI.Services.Categorias
{
    public class CategoriaServices : ICategoriaServices
    {
        private readonly InventarioApiContext _db;
        private readonly IMapper _mapper;

        public CategoriaServices(InventarioApiContext db, IMapper mapper)
        {
            _db = db;
            _mapper = mapper;
        }

        public async Task<int> DeleteCategoria(int Id)
        {
            var categoria = await _db.Categoria.FindAsync(Id);
            if (categoria == null)

                return -1;

            _db.Categoria.Remove(categoria);

            return await _db.SaveChangesAsync();
        }

        public async Task<CategoriaResponse> GetCategoria(int Id)
        {
            var categoria = await _db.Categoria.FindAsync(Id);
            var categoriaResponse = _mapper.Map<Categoria, CategoriaResponse>(categoria);

            return categoriaResponse;
        }

        public async Task<List<CategoriaResponse>> GetCategorias()
        {
            var categoria = await _db.Categoria.ToListAsync();
            var categoriaList = _mapper.Map<List<Categoria>, List<CategoriaResponse>>(categoria);

            return categoriaList;
        }

        public async Task<int> PostCategoria(CategoriaRequest categoria)
        {
            var entity = _mapper.Map<CategoriaRequest, Categoria>(categoria);

            await _db.Categoria.AddAsync(entity);

            return await _db.SaveChangesAsync();
        }

        public async Task<int> PutCategoria(int Id, CategoriaRequest categoria)
        {
            var entity = await _db.Categoria.FindAsync(Id);
            if (entity == null)
                return -1;

            entity.NombreCategoria = categoria.NombreCategoria;

            _db.Categoria.Update(entity);

            return await _db.SaveChangesAsync();
        }
    }
}
