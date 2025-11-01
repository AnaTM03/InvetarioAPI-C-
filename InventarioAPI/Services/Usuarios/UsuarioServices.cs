using AutoMapper;
using InventarioAPI.DTOs;
using InventarioAPI.Models;
using Microsoft.EntityFrameworkCore;

namespace InventarioAPI.Services.Usuarios
{
    public class UsuarioServices : IUsuarioServices
    {
        private readonly InventarioApiContext _db;
        private readonly IMapper _mapper;

        public UsuarioServices(InventarioApiContext db, IMapper mapper)
        {
            _db = db;
            _mapper = mapper;
        }

        public async Task<int> DeleteUsuario(int Id)
        {
            var usuario = await _db.Usuarios.FindAsync(Id);
            if (usuario == null)
                return -1;

            _db.Usuarios.Remove(usuario);

            return await _db.SaveChangesAsync();

        }

        public async Task<UsuarioResponse?> GetUsuario(int Id)
        {
            var usuario = await _db.Usuarios
                .Include(u => u.Rol) //Esto carga el Rol relacionado
                .FirstOrDefaultAsync(u => u.Id == Id);

            if (usuario == null)
                return null;

            var usuarioResponse = _mapper.Map<Usuario, UsuarioResponse>(usuario);
            return usuarioResponse;
        }


        public async Task<List<UsuarioResponse>> GetUsuarios()
        {
            var usuarios = await _db.Usuarios
                .Include(u => u.Rol)
                .ToListAsync();

            var usuariosList = _mapper.Map<List<Usuario>, List< UsuarioResponse >> (usuarios);
            return usuariosList;
        }

        public async Task<UsuarioResponse> Login(UsuarioRecuest usuario)
        {
            var user = await _db.Usuarios.FirstOrDefaultAsync(
                    o => o.Nombre == usuario.Nombre
                    && o.Contrasenia == usuario.Contrasenia
                );

            var userResponse = _mapper.Map<Usuario, UsuarioResponse>(user);
            return userResponse;
        }

        public async Task<int> PostUsuario(UsuarioRecuest usuario)
        {
            var usuarioRequest = _mapper.Map<UsuarioRecuest, Usuario>(usuario);
            await _db.Usuarios.AddAsync(usuarioRequest);
            await _db.SaveChangesAsync();

            return usuarioRequest.Id;
        }

        public async Task<int> PutUsuario(int Id, UsuarioRecuest usuario)
        {
            var entity = await _db.Usuarios.FindAsync(Id);
            if (entity == null)
                return -1;

            entity.RolId = usuario.RolId;
            entity.Nombre = usuario.Nombre;
            entity.Correo = usuario.Correo;
            entity.Contrasenia = usuario.Contrasenia;
            entity.FechaCreacion = usuario.FechaCreacion;

            _db.Usuarios.Update(entity);

            return await _db.SaveChangesAsync();
        }
    }
}
