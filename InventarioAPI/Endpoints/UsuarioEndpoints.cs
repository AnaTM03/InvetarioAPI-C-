using InventarioAPI.DTOs;
using InventarioAPI.Services.Usuarios;
using Microsoft.OpenApi.Models;


namespace InventarioAPI.Endpoints
{
    public static class UsuarioEndpoints
    {
        public static void Add(this IEndpointRouteBuilder routes)
        {
            var group = routes.MapGroup("/api/usuarios").WithTags("Usuarios");

            group.MapGet("/", async (IUsuarioServices usuarioServices) =>
            {
                var usuarios = await usuarioServices.GetUsuarios();

                //200 ok: La solicitud se realizo correctamente
                //y devuelve la lista de usuarios
                return Results.Ok(usuarios);
            }).WithOpenApi(o => new OpenApiOperation(o)
            {
                Summary = "Obtener usuarios",
                Description = "Muestra la lista de todos los usuarios"
            });

            group.MapGet("/{Id}", async ( int Id, IUsuarioServices usuarioServices) => {
                var usuario = await usuarioServices.GetUsuario(Id);
                if (usuario == null)
                    return Results.NotFound(); //404 Not found
                else
                    return Results.Ok(usuario); //200 Ok
            }).WithOpenApi(o => new OpenApiOperation(o)
            {
                Summary = "Obtener usuario",
                Description = "Busca un usuario por Id"
            });

            group.MapPost("/", async (UsuarioRecuest usuario, IUsuarioServices usuarioServices) =>
            {
                if (usuario == null)
                    return Results.BadRequest(); //400 

                var Id = await usuarioServices.PostUsuario(usuario);

                return Results.Created($"api/usuarios/{Id}", usuario); //201 Created
            }).WithOpenApi(o => new OpenApiOperation(o)
            {
                Summary = "Crear usuarios",
                Description = "Crear nuevos usuarios"
            });

            group.MapPut("/{Id}", async (int Id, UsuarioRecuest usuario, IUsuarioServices usuarioServices) =>
            {

                var result = await usuarioServices.PutUsuario(Id, usuario);
                if (result == -1)
                    return Results.NotFound();
                else
                    return Results.Ok(result); //200 Ok

            }).WithOpenApi(o => new OpenApiOperation(o)
            {
                Summary = "Modificar usuarios",
                Description = "Actualiza usuarios"
            });

            group.MapDelete("/{Id}", async (int Id, IUsuarioServices usuarioServices) =>
            {
                var result = await usuarioServices.DeleteUsuario(Id);
                if (result == -1)
                    return Results.NotFound();
                else
                    return Results.NoContent(); //204 No content: usuario eliminado
            }).WithOpenApi(o => new OpenApiOperation(o){
              Summary = "Eliminar usuarios",
              Description = "Eliminar un usuario existente"
            });

        }
    }
}
