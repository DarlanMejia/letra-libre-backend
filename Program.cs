using LetraLibre.Database;
using LetraLibre.Services;
using Microsoft.EntityFrameworkCore;
using Scalar.AspNetCore;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container
builder.Services.AddDbContext<AppDbContext>(options => 
    options.UseSqlite(builder.Configuration.GetConnectionString("DefaultConnection")));

// Registro del servicio de libros -- Darlan Mejia
builder.Services.AddTransient<ILibroService, LibroService>();

// Registro del servicio de pedidos -- Derick
builder.Services.AddTransient<IPedidoService, PedidoService>();

// Registro del servicio de pagos -- Stanly
builder.Services.AddScoped<IPagoService, PagoServiceStripe>();

builder.Services.AddOpenApi();

builder.Services.AddControllers();

var app = builder.Build();

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();
    app.MapScalarApiReference();
}

app.UseHttpsRedirection();
//app.UseCors("CorsPolicy"); // TODO: Darlan - configurar CORS
app.MapControllers();
app.Run();
