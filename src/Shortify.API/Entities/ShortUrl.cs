using System;

namespace Shortify.API.Entities
{
    public class ShortUrl
    {
        public Guid Id { get; set; }
        
        // La URL original larga (ej: https://github.com/marcelo...)
        public string LongUrl { get; set; } = string.Empty;
        
        // El código único generado (ej: "aBc123")
        public string Code { get; set; } = string.Empty;
        
        // URL corta completa para devolver al usuario
        public string ShortenedUrl { get; set; } = string.Empty;
        
        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
        
        // Contador básico para demostrar telemetría/SRE
        public int ClickCount { get; set; }
    }
}