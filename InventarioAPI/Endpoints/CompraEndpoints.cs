using InventarioAPI.DTOs;
using InventarioAPI.Services.Compras;
using InventarioAPI.Services.Ventas;
using Microsoft.OpenApi.Models;

namespace InventarioAPI.Endpoints
{
    public static class CompraEndpoints
    {
        public static void Add(this IEndpointRouteBuilder routes)
        {
            var group = routes.MapGroup("/api/compras").WithTags("compras");

            group.MapGet("/", async (ICompraServices compraServices) =>
            {
                var compras = await compraServices.GetCompras();

                //200 ok: La solicitud se realizo correctamente
                //y devuelve la lista de usuarios
                return Results.Ok(compras);
            }).WithOpenApi(o => new OpenApiOperation(o)
            {
                Summary = "Obtener compras",
                Description = "Muestra la lista de todas las compras"
            });

            group.MapGet("/{Id}", async (int Id, ICompraServices compraServices) => {
                var compra = await compraServices.GetCompra(Id);
                if (compra == null)
                    return Results.NotFound(); //404 Not found
                else
                    return Results.Ok(compra); //200 Ok
            }).WithOpenApi(o => new OpenApiOperation(o)
            {
                Summary = "Obtener compra",
                Description = "Busca una compra por Id"
            });

            group.MapPost("/", async (CompraRequest compra, ICompraServices compraServices) =>
            {
                if (compra == null)
                    return Results.BadRequest(); //400 

                var Id = await compraServices.PostCompra(compra);

                return Results.Created($"api/compras/{Id}", compra); //201 Created
            }).WithOpenApi(o => new OpenApiOperation(o)
            {
                Summary = "Crear compra",
                Description = "Crear nuevas compras"
            });

            group.MapPut("/{Id}", async (int Id, CompraRequest compra, ICompraServices compraServices) =>
            {

                var result = await compraServices.PutCompra(Id, compra);
                if (result == -1)
                    return Results.NotFound();
                else
                    return Results.Ok(result); //200 Ok

            }).WithOpenApi(o => new OpenApiOperation(o)
            {
                Summary = "Modificar compras",
                Description = "Actualiza compras"
            });

            group.MapDelete("/{Id}", async (int Id, ICompraServices compraServices) =>
            {
                var result = await compraServices.DeleteCompra(Id);
                if (result == -1)
                    return Results.NotFound();
                else
                    return Results.NoContent(); //204 No content: usuario eliminado
            }).WithOpenApi(o => new OpenApiOperation(o)
            {
                Summary = "Eliminar compras",
                Description = "Eliminar una compra existente"
            });
        }
    }
}
