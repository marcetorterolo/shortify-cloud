using Microsoft.EntityFrameworkCore;
using Shortify.API.Data;
using Shortify.API.Entities;
using Shortify.API.Common;
using StackExchange.Redis;
using System.Text.Json;
using Shortify.API.Features.CreateShortUrl;
using Shortify.API.Features.RedirectUrl;

var builder = WebApplication.CreateBuilder(args);

// -----------------------------------------------------------------------------
// INFRAESTRUCTURA: INYECCIÓN DE DEPENDENCIAS
// -----------------------------------------------------------------------------

// 1. Configuración de MySQL con Entity Framework Core
var connectionString = builder.Configuration.GetConnectionString("DefaultConnection");
builder.Services.AddDbContext<AppDbContext>(options =>
    options.UseMySql(connectionString, ServerVersion.AutoDetect(connectionString)));

// 2. Configuración de Redis para la capa de Caché
var redisConnectionString = builder.Configuration.GetValue<string>("Redis:ConnectionString") ?? "localhost:6379";
try
{
    var multiplexer = ConnectionMultiplexer.Connect(redisConnectionString);
    builder.Services.AddSingleton<IConnectionMultiplexer>(multiplexer);
}
catch (Exception ex)
{
    Console.WriteLine($"[CRITICAL] No se pudo conectar a Redis: {ex.Message}");
}

// 3. Documentación OpenAPI/Swagger
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

var app = builder.Build();

// -----------------------------------------------------------------------------
// PIPELINE DE REQUISITOS (MIDDLEWARES)
// -----------------------------------------------------------------------------

if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

// Endpoint de Health Check básico para monitoreo (SRE/DevOps)
app.MapGet("/health", () => Results.Ok(new { status = "Healthy", timestamp = DateTime.UtcNow }));

// -----------------------------------------------------------------------------
// AUTOMATIZACIÓN DE DEVOPS: MIGRACIONES AUTOMÁTICAS
// -----------------------------------------------------------------------------
using (var scope = app.Services.CreateScope())
{
    var dbContext = scope.ServiceProvider.GetRequiredService<AppDbContext>();
    try
    {
        // Esto asegura que al levantar la app, las tablas se creen solas en MySQL
        if (dbContext.Database.GetPendingMigrations().Any())
        {
            dbContext.Database.Migrate();
            Console.WriteLine("[DEVOPS-INFO] Migraciones de base de datos aplicadas exitosamente.");
        }
    }
    catch (Exception ex)
    {
        Console.WriteLine($"[DEVOPS-ERROR] Falló la migración automática de la DB: {ex.Message}");
    }
}

// -----------------------------------------------------------------------------
// REGISTRO DE ENDPOINTS (VERTICAL SLICES)
// -----------------------------------------------------------------------------
app.MapCreateShortUrl();
app.MapRedirectUrl();

app.Run();