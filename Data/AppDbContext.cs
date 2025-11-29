using EcoTrackAPI.Models;
using Microsoft.EntityFrameworkCore;

namespace EcoTrackAPI.Data
{
    public class AppDbContext : DbContext
    {
        public AppDbContext(DbContextOptions<AppDbContext> options) : base(options) { }

        public DbSet<Recurso> Recursos { get; set; }
        public DbSet<Leitura> Leituras { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            modelBuilder.Entity<Recurso>()
                .HasDiscriminator<string>("TipoRecurso")
                .HasValue<Energia>("Energia")
                .HasValue<Agua>("Agua")
                .HasValue<Residuo>("Residuo");

            base.OnModelCreating(modelBuilder);
        }
    }
}