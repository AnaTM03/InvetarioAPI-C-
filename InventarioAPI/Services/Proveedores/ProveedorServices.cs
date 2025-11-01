using AutoMapper;
using InventarioAPI.DTOs;
using InventarioAPI.Models;
using Microsoft.EntityFrameworkCore;

namespace InventarioAPI.Services.Proveedores
{
    public class ProveedorServices : IProveedorServices
    {
        private readonly InventarioApiContext _db;
        private readonly IMapper _mapper;

        public ProveedorServices(InventarioApiContext db, IMapper mapper)
        {
            _db = db;
            _mapper = mapper;
        }

        public async Task<int> DeleteProveedor(int Id)
        {
            var proveedor = await _db.Proveedors.FindAsync(Id);
            if (proveedor == null)

                return -1;

            _db.Proveedors.Remove(proveedor);

            return await _db.SaveChangesAsync();
        }

        public async Task<ProveedorResponse> GetProveedor(int Id)
        {
            var proveedor = await _db.Proveedors.FindAsync(Id);
            var proveedorResponse = _mapper.Map<Proveedor, ProveedorResponse>(proveedor);

            return proveedorResponse;
        }

        public async Task<List<ProveedorResponse>> GetProveedores()
        {
            var proveedores = await _db.Proveedors.ToListAsync();
            var proveedoresList = _mapper.Map<List<Proveedor>, List<ProveedorResponse>>(proveedores);

            return proveedoresList;
        }

        public async Task<int> PostProveedor(ProveedorRequest proveedor)
        {
            var entity = _mapper.Map<ProveedorRequest, Proveedor>(proveedor);

            await _db.Proveedors.AddAsync(entity);

            return await _db.SaveChangesAsync();
        }

        public async Task<int> PutProveedor(int Id, ProveedorRequest proveedor)
        {
            var entity = await _db.Proveedors.FindAsync(Id);
            if (entity == null)
                return -1;

            entity.NombreProveedor = proveedor.NombreProveedor;
            entity.Representante = proveedor.Representante;
            entity.Telefono = proveedor.Telefono;
            entity.Correo = proveedor.Correo;

            _db.Proveedors.Update(entity);

            return await _db.SaveChangesAsync();
        }
    }
}
