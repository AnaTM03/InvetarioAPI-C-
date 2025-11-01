using AutoMapper;
using InventarioAPI.DTOs;
using InventarioAPI.Models;
using Microsoft.EntityFrameworkCore;

namespace InventarioAPI.Services.Ventas
{
    public class VentaServices : IVentaServices
    {
        private readonly InventarioApiContext _db;
        private readonly IMapper _mapper;

        public VentaServices(InventarioApiContext db, IMapper mapper)
        {
            _db = db;
            _mapper = mapper;
        }

        public async Task<int> DeleteVenta(int Id)
        {
            var venta = await _db.Venta.FindAsync(Id);
            if (venta == null)

                return -1;

            _db.Venta.Remove(venta);

            return await _db.SaveChangesAsync();
        }

        public async Task<VentaResponse> GetVenta(int Id)
        {
            var venta = await _db.Venta.FindAsync(Id);
            var ventaResponse = _mapper.Map<Venta, VentaResponse>(venta);

            return ventaResponse;
        }

        public async Task<List<VentaResponse>> GetVentas()
        {
            var venta = await _db.Venta.ToListAsync();
            var ventaList = _mapper.Map<List<Venta>, List<VentaResponse>>(venta);

            return ventaList;
        }

        public async Task<int> PostVenta(VentaRequest venta)
        {
            var entity = _mapper.Map<VentaRequest, Venta>(venta);

            await _db.Venta.AddAsync(entity);

            return await _db.SaveChangesAsync();
        }

        public async Task<int> PutVenta(int Id, VentaRequest venta)
        {
            var entity = await _db.Venta.FindAsync(Id);
            if (entity == null)
                return -1;

            entity.ProductoId = venta.ProductoId;
            entity.UsuarioId = venta.UsuarioId;
            entity.ClienteId = venta.ClienteId;
            entity.PrecioUnitario = venta.PrecioUnitario;
            entity.Subtotal = venta.Subtotal;
            entity.Total = venta.Total;
            entity.FechaVenta = venta.FechaVenta;

            _db.Venta.Update(entity);

            return await _db.SaveChangesAsync();
        }
    }
}
