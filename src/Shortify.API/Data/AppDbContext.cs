using Microsoft.EntityFrameworkCore;
using Shortify.API.Entities;

namespace Shortify.API.Data
{
    public class AppDbContext : DbContext
    {
        public AppDbContext(DbContextOptions<AppDbContext> options) : base(options)
        {
        }

        public DbSet<ShortUrl> ShortUrls => Set<ShortUrl>();

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            modelBuilder.Entity<ShortUrl>(entity =>
            {
                entity.HasKey(e => e.Id);
                
                entity.Property(e => e.LongUrl)
                    .IsRequired()
                    .HasMaxLength(2048); // Estándar máximo de longitud de URL

                entity.Property(e => e.Code)
                    .IsRequired()
                    .HasMaxLength(10);
                
                // Índice único para asegurar rendimiento óptimo en la búsqueda por código
                entity.HasIndex(e => e.Code)
                    .IsUnique();
            });
        }
    }
}