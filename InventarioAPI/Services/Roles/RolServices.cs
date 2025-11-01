using AutoMapper;
using InventarioAPI.DTOs;
using InventarioAPI.Models;
using Microsoft.EntityFrameworkCore;

namespace InventarioAPI.Services.Roles
{
    public class RolServices : IRolServices
    {
        private readonly InventarioApiContext _db;
        private readonly IMapper _mapper;

        public RolServices(InventarioApiContext db, IMapper mapper)
        {
            _db = db;
            _mapper = mapper;
        }

        public async Task<int> DeleteRol(int Id)
        {
            var rol = await _db.Rols.FindAsync(Id);
            if (rol == null)

                return -1;

            _db.Rols.Remove(rol);

            return await _db.SaveChangesAsync();
        }

        public async Task<RolResponse> GetRol(int Id)
        {
            var rol = await _db.Rols.FindAsync(Id);
            var rolResponse = _mapper.Map<Rol, RolResponse>(rol);

            return rolResponse;
        }

        public async Task<List<RolResponse>> GetRoles()
        {
            var rols = await _db.Rols.ToListAsync();
            var rolsList = _mapper.Map<List<Rol>, List<RolResponse>>(rols);

            return rolsList;
        }

        public async Task<int> PostRol(RolRequest rol)
        {
            var entity = _mapper.Map<RolRequest, Rol>(rol);

            await _db.Rols.AddAsync(entity);

            return await _db.SaveChangesAsync();
        }

        public async Task<int> PutRol(int Id, RolRequest rol)
        {
            var entity = await _db.Rols.FindAsync(Id);
            if (entity == null)
                return -1;

            entity.NombreRol = rol.NombreRol;

            _db.Rols.Update(entity);

            return await _db.SaveChangesAsync();

        }
    }
}
