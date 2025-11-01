using InventarioAPI.DTOs;
using InventarioAPI.Services.Clientes;
using InventarioAPI.Services.Roles;
using Microsoft.OpenApi.Models;

namespace InventarioAPI.Endpoints
{
    public static class ClienteEndpoints
    {
        public static void Add(this IEndpointRouteBuilder routes)
        {
            var group = routes.MapGroup("/api/clientes").WithTags("Clientes");

            group.MapGet("/", async (IClienteServices clienteServices) =>
            {
                var clientes = await clienteServices.GetClientes();

                //200 ok: La solicitud se realizo correctamente
                //y devuelve la lista de usuarios
                return Results.Ok(clientes);
            }).WithOpenApi(o => new OpenApiOperation(o)
            {
                Summary = "Obtener clientes",
                Description = "Muestra la lista de todos los clientes"
            });

            group.MapGet("/{Id}", async (int Id, IClienteServices clienteServices) => {
                var cliente = await clienteServices.GetCliente(Id);
                if (cliente == null)
                    return Results.NotFound(); //404 Not found
                else
                    return Results.Ok(cliente); //200 Ok
            }).WithOpenApi(o => new OpenApiOperation(o)
            {
                Summary = "Obtener cliente",
                Description = "Busca un cliente por Id"
            });

            group.MapPost("/", async (ClienteRequest cliente, IClienteServices clienteServices) =>
            {
                if (cliente == null)
                    return Results.BadRequest(); //400 

                var Id = await clienteServices.PostCliente(cliente);

                return Results.Created($"api/roles/{Id}", cliente); //201 Created
            }).WithOpenApi(o => new OpenApiOperation(o)
            {
                Summary = "Crear cliente",
                Description = "Crear nuevos clientes"
            });

            group.MapPut("/{Id}", async (int Id, ClienteRequest cliente, IClienteServices clienteServices) =>
            {

                var result = await clienteServices.PutCliente(Id, cliente);
                if (result == -1)
                    return Results.NotFound();
                else
                    return Results.Ok(result); //200 Ok

            }).WithOpenApi(o => new OpenApiOperation(o)
            {
                Summary = "Modificar clientes",
                Description = "Actualiza clientes"
            });

            group.MapDelete("/{Id}", async (int Id, IClienteServices clienteServices) =>
            {
                var result = await clienteServices.DeleteCliente(Id);
                if (result == -1)
                    return Results.NotFound();
                else
                    return Results.NoContent(); //204 No content: usuario eliminado
            }).WithOpenApi(o => new OpenApiOperation(o)
            {
                Summary = "Eliminar clientes",
                Description = "Eliminar un cliente existente"
            });
        }
    }
}
