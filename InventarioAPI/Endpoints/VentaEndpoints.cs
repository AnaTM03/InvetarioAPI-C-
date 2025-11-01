using InventarioAPI.DTOs;
using InventarioAPI.Services.Productos;
using InventarioAPI.Services.Ventas;
using Microsoft.OpenApi.Models;

namespace InventarioAPI.Endpoints
{
    public static class VentaEndpoints
    {
        public static void Add(this IEndpointRouteBuilder routes)
        {
            var group = routes.MapGroup("/api/ventas").WithTags("Ventas");

            group.MapGet("/", async (IVentaServices ventaServices) =>
            {
                var ventas = await ventaServices.GetVentas();

                //200 ok: La solicitud se realizo correctamente
                //y devuelve la lista de usuarios
                return Results.Ok(ventas);
            }).WithOpenApi(o => new OpenApiOperation(o)
            {
                Summary = "Obtener ventas",
                Description = "Muestra la lista de todos las ventas"
            });

            group.MapGet("/{Id}", async (int Id, IVentaServices ventaServices) => {
                var venta = await ventaServices.GetVenta(Id);
                if (venta == null)
                    return Results.NotFound(); //404 Not found
                else
                    return Results.Ok(venta); //200 Ok
            }).WithOpenApi(o => new OpenApiOperation(o)
            {
                Summary = "Obtener venta",
                Description = "Busca un venta por Id"
            });

            group.MapPost("/", async (VentaRequest venta, IVentaServices ventaServices) =>
            {
                if (venta == null)
                    return Results.BadRequest(); //400 

                var Id = await ventaServices.PostVenta(venta);

                return Results.Created($"api/ventas/{Id}", venta); //201 Created
            }).WithOpenApi(o => new OpenApiOperation(o)
            {
                Summary = "Crear venta",
                Description = "Crear nuevas ventas"
            });

            group.MapPut("/{Id}", async (int Id, VentaRequest venta, IVentaServices ventaServices) =>
            {

                var result = await ventaServices.PutVenta(Id, venta);
                if (result == -1)
                    return Results.NotFound();
                else
                    return Results.Ok(result); //200 Ok

            }).WithOpenApi(o => new OpenApiOperation(o)
            {
                Summary = "Modificar ventas",
                Description = "Actualiza ventas"
            });

            group.MapDelete("/{Id}", async (int Id, IVentaServices ventaServices) =>
            {
                var result = await ventaServices.DeleteVenta(Id);
                if (result == -1)
                    return Results.NotFound();
                else
                    return Results.NoContent(); //204 No content: usuario eliminado
            }).WithOpenApi(o => new OpenApiOperation(o)
            {
                Summary = "Eliminar ventas",
                Description = "Eliminar una venta existente"
            });
        }
    }
}
