using InventarioAPI.DTOs;
using InventarioAPI.Endpoints;
using InventarioAPI.Models;
using InventarioAPI.Services.Categorias;
using InventarioAPI.Services.Clientes;
using InventarioAPI.Services.Compras;
using InventarioAPI.Services.Productos;
using InventarioAPI.Services.Proveedores;
using InventarioAPI.Services.Roles;
using InventarioAPI.Services.Usuarios;
using InventarioAPI.Services.Ventas;
using Microsoft.EntityFrameworkCore;
using System.Reflection;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.
// Learn more about configuring Swagger/OpenAPI at https://aka.ms/aspnetcore/swashbuckle
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

builder.Services.AddDbContext<InventarioApiContext>(
    o=>o.UseSqlServer(builder.Configuration.GetConnectionString("InventarioApiDbConnection"))
    );

builder.Services.AddAutoMapper(AppDomain.CurrentDomain.GetAssemblies());


builder.Services.AddScoped<IUsuarioServices, UsuarioServices>();
builder.Services.AddScoped<IRolServices, RolServices>();
builder.Services.AddScoped<IClienteServices, ClienteServices>();
builder.Services.AddScoped<IProveedorServices, ProveedorServices>();
builder.Services.AddScoped<ICategoriaServices, CategoriaServices>();
builder.Services.AddScoped<IProductoServices, ProductoServices>();
builder.Services.AddScoped<IVentaServices, VentaServices>();
builder.Services.AddScoped<ICompraServices, CompraServices>();

var app = builder.Build();

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.UseHttpsRedirection();

app.UseEndpoints();


app.Run();
