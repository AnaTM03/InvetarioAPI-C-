using InventarioAPI.DTOs;
using InventarioAPI.Models;
using InventarioAPI.Services.Roles;
using InventarioAPI.Services.Usuarios;
using Microsoft.OpenApi.Models;

namespace InventarioAPI.Endpoints
{
    public static class RolEndpoints
    {
        public static void Add(this IEndpointRouteBuilder routes){
            var group = routes.MapGroup("/api/roles").WithTags("Roles");

            group.MapGet("/", async (IRolServices rolServices) =>
            {
                var roles = await rolServices.GetRoles();

                //200 ok: La solicitud se realizo correctamente
                //y devuelve la lista de usuarios
                return Results.Ok(roles);
            }).WithOpenApi(o => new OpenApiOperation(o)
            {
                Summary = "Obtener roles",
                Description = "Muestra la lista de todos los roles"
            });

            group.MapGet("/{Id}", async (int Id, IRolServices rolServices) => {
                var rol = await rolServices.GetRol(Id);
                if (rol == null)
                    return Results.NotFound(); //404 Not found
                else
                    return Results.Ok(rol); //200 Ok
            }).WithOpenApi(o => new OpenApiOperation(o)
            {
                Summary = "Obtener rol",
                Description = "Busca un rol por Id"
            });

            group.MapPost("/", async (RolRequest rol, IRolServices rolServices) =>
            {
                if (rol == null)
                    return Results.BadRequest(); //400 

                var Id = await rolServices.PostRol(rol);

                return Results.Created($"api/roles/{Id}", rol); //201 Created
            }).WithOpenApi(o => new OpenApiOperation(o)
            {
                Summary = "Crear roles",
                Description = "Crear nuevos roles"
            });

            group.MapPut("/{Id}", async (int Id, RolRequest rol, IRolServices rolServices) =>
            {

                var result = await rolServices.PutRol(Id, rol);
                if (result == -1)
                    return Results.NotFound();
                else
                    return Results.Ok(result); //200 Ok

            }).WithOpenApi(o => new OpenApiOperation(o)
            {
                Summary = "Modificar roles",
                Description = "Actualiza roles"
            });

            group.MapDelete("/{Id}", async (int Id, IRolServices rolServices) =>
            {
                var result = await rolServices.DeleteRol(Id);
                if (result == -1)
                    return Results.NotFound();
                else
                    return Results.NoContent(); //204 No content: usuario eliminado
            }).WithOpenApi(o => new OpenApiOperation(o)
            {
                Summary = "Eliminar roles",
                Description = "Eliminar un rol existente"
            });
        }
    }
}
