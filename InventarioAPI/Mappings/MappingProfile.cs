using AutoMapper;
using InventarioAPI.DTOs;
using InventarioAPI.Models;

namespace InventarioAPI.Mappings
{
    public class MappingProfile : Profile
    {
        public MappingProfile()
        {
            //Modelo - DTO

            CreateMap<Usuario, UsuarioResponse>();
            CreateMap<Rol, RolResponse>();
            CreateMap<Cliente, ClienteResponse>();
            CreateMap<Proveedor, ProveedorResponse>();
            CreateMap<Categoria, CategoriaResponse>();
            CreateMap<Producto, ProductoResponse>();
            CreateMap<Venta, VentaResponse>();
            CreateMap<Compra, CompraResponse>();

            //DTO - Modelo

            CreateMap<UsuarioRecuest, Usuario>();
            CreateMap<RolRequest, Rol>();
            CreateMap<ClienteRequest, Cliente>();
            CreateMap<ProveedorRequest, Proveedor>();
            CreateMap<CategoriaRequest, Categoria>();
            CreateMap<ProductoRequest, Producto>();
            CreateMap<VentaRequest, Venta>();
            CreateMap<CompraRequest, Compra>();
        }
    }
}
