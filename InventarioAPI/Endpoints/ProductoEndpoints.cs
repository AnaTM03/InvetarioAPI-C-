using InventarioAPI.DTOs;
using InventarioAPI.Services.Clientes;
using InventarioAPI.Services.Productos;
using Microsoft.OpenApi.Models;

namespace InventarioAPI.Endpoints
{
    public static class ProductoEndpoints
    {
        public static void Add(this IEndpointRouteBuilder routes)
        {
            var group = routes.MapGroup("/api/productos").WithTags("productos");

            group.MapGet("/", async (IProductoServices productoServices) =>
            {
                var productos = await productoServices.GetProductos();

                //200 ok: La solicitud se realizo correctamente
                //y devuelve la lista de usuarios
                return Results.Ok(productos);
            }).WithOpenApi(o => new OpenApiOperation(o)
            {
                Summary = "Obtener productos",
                Description = "Muestra la lista de todos los productos"
            });

            group.MapGet("/{Id}", async (int Id, IProductoServices productoServices) => {
                var producto = await productoServices.GetProducto(Id);
                if (producto == null)
                    return Results.NotFound(); //404 Not found
                else
                    return Results.Ok(producto); //200 Ok
            }).WithOpenApi(o => new OpenApiOperation(o)
            {
                Summary = "Obtener producto",
                Description = "Busca un produco por Id"
            });

            group.MapPost("/", async (ProductoRequest producto, IProductoServices productoServices) =>
            {
                if (producto == null)
                    return Results.BadRequest(); //400 

                var Id = await productoServices.PostProducto(producto);

                return Results.Created($"api/productos/{Id}", producto                                                                            ); //201 Created
            }).WithOpenApi(o => new OpenApiOperation(o)
            {
                Summary = "Crear producto",
                Description = "Crear nuevos productos"
            });

            group.MapPut("/{Id}", async (int Id, ProductoRequest producto, IProductoServices productoServices) =>
            {

                var result = await productoServices.PutProducto(Id, producto);
                if (result == -1)
                    return Results.NotFound();
                else
                    return Results.Ok(result); //200 Ok

            }).WithOpenApi(o => new OpenApiOperation(o)
            {
                Summary = "Modificar productos",
                Description = "Actualiza productos"
            });

            group.MapDelete("/{Id}", async (int Id, IProductoServices productoServices) =>
            {
                var result = await productoServices.DeleteProducto(Id);
                if (result == -1)
                    return Results.NotFound();
                else
                    return Results.NoContent(); //204 No content: usuario eliminado
            }).WithOpenApi(o => new OpenApiOperation(o)
            {
                Summary = "Eliminar productos",
                Description = "Eliminar un producto existente"
            });
        }
    }
}

