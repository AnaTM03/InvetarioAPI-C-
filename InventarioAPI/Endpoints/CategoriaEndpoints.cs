using InventarioAPI.DTOs;
using InventarioAPI.Services.Categorias;
using InventarioAPI.Services.Clientes;
using Microsoft.OpenApi.Models;

namespace InventarioAPI.Endpoints
{
    public static class CategoriaEndpoints
    {
        public static void Add(this IEndpointRouteBuilder routes)
        {
            var group = routes.MapGroup("/api/categorias").WithTags("Categorias");

            group.MapGet("/", async (ICategoriaServices categoriaServices) =>
            {
                var categorias = await categoriaServices.GetCategorias();

                //200 ok: La solicitud se realizo correctamente
                //y devuelve la lista de usuarios
                return Results.Ok(categorias);
            }).WithOpenApi(o => new OpenApiOperation(o)
            {
                Summary = "Obtener categorias",
                Description = "Muestra la lista de todas las categorias"
            });

            group.MapGet("/{Id}", async (int Id, ICategoriaServices categoriaServices) => {
                var categoria = await categoriaServices.GetCategoria(Id);
                if (categoria == null)
                    return Results.NotFound(); //404 Not found
                else
                    return Results.Ok(categoria); //200 Ok
            }).WithOpenApi(o => new OpenApiOperation(o)
            {
                Summary = "Obtener categoria",
                Description = "Busca una categoria por Id"
            });

            group.MapPost("/", async (CategoriaRequest categoria, ICategoriaServices categoriaServices) =>
            {
                if (categoria == null)
                    return Results.BadRequest(); //400 

                var Id = await categoriaServices.PostCategoria(categoria);

                return Results.Created($"api/roles/{Id}", categoria); //201 Created
            }).WithOpenApi(o => new OpenApiOperation(o)
            {
                Summary = "Crear categoria",
                Description = "Crear nuevas categorias"
            });

            group.MapPut("/{Id}", async (int Id, CategoriaRequest categoria, ICategoriaServices categoriaServices) =>
            {

                var result = await categoriaServices.PutCategoria(Id, categoria);
                if (result == -1)
                    return Results.NotFound();
                else
                    return Results.Ok(result); //200 Ok

            }).WithOpenApi(o => new OpenApiOperation(o)
            {
                Summary = "Modificar categoria",
                Description = "Actualiza Categorias"
            });

            group.MapDelete("/{Id}", async (int Id, ICategoriaServices categoriaServices) =>
            {
                var result = await categoriaServices.DeleteCategoria(Id);
                if (result == -1)
                    return Results.NotFound();
                else
                    return Results.NoContent(); //204 No content: usuario eliminado
            }).WithOpenApi(o => new OpenApiOperation(o)
            {
                Summary = "Eliminar categorias",
                Description = "Eliminar una categoria existente"
            });
        }
    }
}
