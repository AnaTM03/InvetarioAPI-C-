using InventarioAPI.DTOs;
using InventarioAPI.Services.Clientes;
using InventarioAPI.Services.Proveedores;
using Microsoft.OpenApi.Models;

namespace InventarioAPI.Endpoints
{
    public static class ProveedorEndpoints
    {
        public static void Add(this IEndpointRouteBuilder routes)
        {
            var group = routes.MapGroup("/api/provedores").WithTags("Proveedores");

            group.MapGet("/", async (IProveedorServices proveedorServices) =>
            {
                var proveedores = await proveedorServices.GetProveedores();

                //200 ok: La solicitud se realizo correctamente
                //y devuelve la lista de usuarios
                return Results.Ok(proveedores);
            }).WithOpenApi(o => new OpenApiOperation(o)
            {
                Summary = "Obtener proveedores",
                Description = "Muestra la lista de todos los proveedores"
            });

            group.MapGet("/{Id}", async (int Id, IProveedorServices proveedorServices) => {
                var proveedor = await proveedorServices.GetProveedor(Id);
                if (proveedor == null)
                    return Results.NotFound(); //404 Not found
                else
                    return Results.Ok(proveedor); //200 Ok
            }).WithOpenApi(o => new OpenApiOperation(o)
            {
                Summary = "Obtener proveedor",
                Description = "Busca un proveedor por Id"
            });

            group.MapPost("/", async (ProveedorRequest proveedor, IProveedorServices proveedorServices) =>
            {
                if (proveedor == null)
                    return Results.BadRequest(); //400 

                var Id = await proveedorServices.PostProveedor(proveedor);

                return Results.Created($"api/proveedores/{Id}", proveedor); //201 Created
            }).WithOpenApi(o => new OpenApiOperation(o)
            {
                Summary = "Crear proeedor",
                Description = "Crear nuevos proveedores"
            });

            group.MapPut("/{Id}", async (int Id, ProveedorRequest proveedor, IProveedorServices proveedorServices) =>
            {

                var result = await proveedorServices.PutProveedor(Id, proveedor);
                if (result == -1)
                    return Results.NotFound();
                else
                    return Results.Ok(result); //200 Ok

            }).WithOpenApi(o => new OpenApiOperation(o)
            {
                Summary = "Modificar preedor",
                Description = "Actualiza proveedores"
            });

            group.MapDelete("/{Id}", async (int Id, IProveedorServices proveedorServices) =>
            {
                var result = await proveedorServices.DeleteProveedor(Id);
                if (result == -1)
                    return Results.NotFound();
                else
                    return Results.NoContent(); //204 No content: usuario eliminado
            }).WithOpenApi(o => new OpenApiOperation(o)
            {
                Summary = "Eliminar proveedor",
                Description = "Eliminar un proveedor existente"
            });
        }
    }
}
