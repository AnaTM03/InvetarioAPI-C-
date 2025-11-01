namespace InventarioAPI.Endpoints
{
    public static class Startup
    {
        public static void UseEndpoints(this WebApplication app)
        {
            UsuarioEndpoints.Add(app);
            RolEndpoints.Add(app);
            ClienteEndpoints.Add(app);
            ProveedorEndpoints.Add(app);
            CategoriaEndpoints.Add(app);
            ProductoEndpoints.Add(app);
            VentaEndpoints.Add(app);
            CompraEndpoints.Add(app);
        }
    }
}
