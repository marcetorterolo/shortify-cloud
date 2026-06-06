using Microsoft.EntityFrameworkCore;
using Shortify.API.Common;
using Shortify.API.Data;
using Shortify.API.Entities;
using StackExchange.Redis;
using System.Text.Json;
using Microsoft.AspNetCore.Http;

namespace Shortify.API.Features.CreateShortUrl
{
    public record ShortenRequest(string LongUrl);
    public record ShortenResponse(string ShortUrl);

    public static class CreateShortUrlEndpoint
    {
        public static void MapCreateShortUrl(this IEndpointRouteBuilder app)
        {
            app.MapPost("/shorten", async (ShortenRequest request, AppDbContext dbContext, IConnectionMultiplexer redis, IConfiguration configuration) =>
            {
                // 1. Validación básica de la URL
                if (!Uri.TryCreate(request.LongUrl, UriKind.Absolute, out _))
                {
                    return Results.BadRequest("La URL proporcionada no tiene un formato válido.");
                }

                // 2. Crear la entidad base para obtener un ID único correlativo de MySQL
                var shortUrlEntity = new ShortUrl
                {
                    LongUrl = request.LongUrl,
                    CreatedAt = DateTime.UtcNow
                };

                dbContext.ShortUrls.Add(shortUrlEntity);
                await dbContext.SaveChangesAsync(); // MySQL genera el ID autoincremental / UUID aquí

                // 3. Convertir el ID a código Base62 usando una porción numérica única
                // Para este ejemplo simple, usamos una semilla basada en los ticks o el hash del Id
                long numericId = Math.Abs(shortUrlEntity.Id.GetHashCode());
                string code = Base62Converter.Encode(numericId);

                // 4. Actualizar la entidad con su código final
                var baseUrl = configuration.GetValue<string>("Settings:BaseUrl") ?? "http://localhost:5000/";
                shortUrlEntity.Code = code;
                shortUrlEntity.ShortenedUrl = $"{baseUrl}{code}";

                await dbContext.SaveChangesAsync();

                // 5. DEVOPS & PERFORMANCE: Guardar en la Caché de Redis para lecturas instantáneas
                var cacheDb = redis.GetDatabase();
                var cacheExpiration = TimeSpan.FromDays(30); // Tiempo de vida de la caché
                await cacheDb.StringSetAsync(code, shortUrlEntity.LongUrl, cacheExpiration);

                return Results.Ok(new ShortenResponse(shortUrlEntity.ShortenedUrl));
            })
            .WithName("ShortenUrl")
            .WithOpenApi();
        }
    }
}