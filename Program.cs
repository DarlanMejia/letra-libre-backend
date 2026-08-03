using LetraLibre.Database;
using LetraLibre.Services;
using Microsoft.EntityFrameworkCore;
using Scalar.AspNetCore;

var builder = WebApplication.CreateBuilder(args);

// Configuración de la base de datos SQLite.
builder.Services.AddDbContext<AppDbContext>(options =>
    options.UseSqlite(
        builder.Configuration.GetConnectionString("DefaultConnection")
    )
);

// Registro del servicio de libros -- Darlan Mejia.
builder.Services.AddTransient<ILibroService, LibroService>();

// Registro del servicio de pedidos -- Derick.
builder.Services.AddTransient<IPedidoService, PedidoService>();

// Registro del servicio de pagos -- Stanly.
builder.Services.AddScoped<IPagoService, PagoServiceStripe>();

// Permite que el frontend de React se comunique con la API.
builder.Services.AddCors(options =>
{
    options.AddPolicy("FrontendPolicy", policy =>
    {
        policy
            .WithOrigins("http://localhost:5173")
            .AllowAnyHeader()
            .AllowAnyMethod();
    });
});

builder.Services.AddOpenApi();
builder.Services.AddControllers();

var app = builder.Build();

// Aplica las migraciones y agrega los libros iniciales
// que todavía no existan en la base de datos.
await DatabaseSeeder.SeedAsync(app.Services);

// OpenAPI y Scalar solamente durante desarrollo.
if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();
    app.MapScalarApiReference();
}

app.UseHttpsRedirection();

// La política debe aplicarse antes de mapear los controladores.
app.UseCors("FrontendPolicy");

app.MapControllers();

app.Run();