using AutoMapper;
using InventarioAPI.DTOs;
using InventarioAPI.Models;
using Microsoft.EntityFrameworkCore;

namespace InventarioAPI.Services.Compras
{
    public class CompraServices : ICompraServices
    {
        private readonly InventarioApiContext _db;
        private readonly IMapper _mapper;

        public CompraServices(InventarioApiContext db, IMapper mapper)
        {
            _db = db;
            _mapper = mapper;
        }

        public async Task<int> DeleteCompra(int Id)
        {
            var compra = await _db.Compras.FindAsync(Id);
            if (compra == null)

                return -1;

            _db.Compras.Remove(compra);

            return await _db.SaveChangesAsync();
        }

        public async Task<CompraResponse> GetCompra(int Id)
        {
            var compra = await _db.Compras.FindAsync(Id);
            var compraResponse = _mapper.Map<Compra, CompraResponse>(compra);

            return compraResponse;
        }

        public async Task<List<CompraResponse>> GetCompras()
        {
            var compra = await _db.Compras.ToListAsync();
            var compraList = _mapper.Map<List<Compra>, List<CompraResponse>>(compra);

            return compraList;
        }

        public async Task<int> PostCompra(CompraRequest compra)
        {
            var entity = _mapper.Map<CompraRequest, Compra>(compra);

            await _db.Compras.AddAsync(entity);

            return await _db.SaveChangesAsync();
        }

        public async Task<int> PutCompra(int Id, CompraRequest compra)
        {
            var entity = await _db.Compras.FindAsync(Id);
            if (entity == null)
                return -1;

            entity.UsuarioId = compra.UsuarioId;
            entity.ProveedorId = compra.ProveedorId;
            entity.ProductoId = compra.ProductoId;
            entity.Cantidad = compra.Cantidad;
            entity.Precio = compra.Precio;
            entity.Subtotal = compra.Subtotal;
            entity.Total = compra.Total;

            _db.Compras.Update(entity);

            return await _db.SaveChangesAsync();
        }
    }
}
