using Microsoft.EntityFrameworkCore;
using Shortify.API.Data;
using StackExchange.Redis;
using Microsoft.AspNetCore.Http;

namespace Shortify.API.Features.RedirectUrl
{
    public static class RedirectUrlEndpoint
    {
        public static void MapRedirectUrl(this IEndpointRouteBuilder app)
        {
            app.MapGet("/{code}", async (string code, AppDbContext dbContext, IConnectionMultiplexer redis) =>
            {
                var cacheDb = redis.GetDatabase();

                // 1. INTENTO EN CACHÉ: Buscar el código en Redis
                string? cachedLongUrl = await cacheDb.StringGetAsync(code);
                if (!string.IsNullOrEmpty(cachedLongUrl))
                {
                    // Incremento asíncrono en background del contador (Métrica útil para SRE)
                    _ = Task.Run(async () => {
                        var urlObj = await dbContext.ShortUrls.FirstOrDefaultAsync(x => x.Code == code);
                        if (urlObj != null)
                        {
                            urlObj.ClickCount++;
                            await dbContext.SaveChangesAsync();
                        }
                    });

                    return Results.Redirect(cachedLongUrl, permanent: false); // HTTP 302 Found
                }

                // 2. INTENTO EN BASE DE DATOS: Si no estaba en Redis, ir a MySQL
                var shortUrl = await dbContext.ShortUrls.FirstOrDefaultAsync(x => x.Code == code);
                if (shortUrl == null)
                {
                    return Results.NotFound("La URL corta solicitada no existe o ha expirado.");
                }

                // 3. ACTUALIZAR CACHÉ: Volver a llenar Redis para la próxima consulta
                await cacheDb.StringSetAsync(code, shortUrl.LongUrl, TimeSpan.FromDays(30));

                // Actualizar métricas de click
                shortUrl.ClickCount++;
                await dbContext.SaveChangesAsync();

                return Results.Redirect(shortUrl.LongUrl, permanent: false);
            })
            .WithName("RedirectUrl")
            .WithOpenApi();
        }
    }
}