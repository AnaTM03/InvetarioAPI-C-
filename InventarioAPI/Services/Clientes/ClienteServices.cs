using AutoMapper;
using InventarioAPI.DTOs;
using InventarioAPI.Models;
using Microsoft.EntityFrameworkCore;

namespace InventarioAPI.Services.Clientes
{
    public class ClienteServices : IClienteServices
    {
        private readonly InventarioApiContext _db;
        private readonly IMapper _mapper;

        public ClienteServices(InventarioApiContext db, IMapper mapper)
        {
            _db = db;
            _mapper = mapper;
        }

        public async Task<int> DeleteCliente(int Id)
        {
            var cliente = await _db.Clientes.FindAsync(Id);
            if (cliente == null)

                return -1;

            _db.Clientes.Remove(cliente);

            return await _db.SaveChangesAsync();
        }

        public async Task<ClienteResponse> GetCliente(int Id)
        {
            var cliente = await _db.Clientes.FindAsync(Id);
            var clienteResponse = _mapper.Map<Cliente, ClienteResponse>(cliente);

            return clienteResponse;
        }

        public async Task<List<ClienteResponse>> GetClientes()
        {
            var clientes = await _db.Clientes.ToListAsync();
            var clientesList = _mapper.Map<List<Cliente>, List<ClienteResponse>>(clientes);

            return clientesList;
        }

        public async Task<int> PostCliente(ClienteRequest cliente)
        {
            var entity = _mapper.Map<ClienteRequest, Cliente>(cliente);

            await _db.Clientes.AddAsync(entity);

            return await _db.SaveChangesAsync();
        }

        public async Task<int> PutCliente(int Id, ClienteRequest cliente)
        {
            var entity = await _db.Clientes.FindAsync(Id);
            if (entity == null)
                return -1;

            entity.NombreCliente = cliente.NombreCliente;
            entity.Correo = cliente.Correo;
            entity.Telefono = cliente.Telefono;
            entity.Direccion = cliente.Direccion;

            _db.Clientes.Update(entity);

            return await _db.SaveChangesAsync();
        }
    }
}
