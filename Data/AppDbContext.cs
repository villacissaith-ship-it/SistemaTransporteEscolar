using Microsoft.EntityFrameworkCore;
using SistemaTransporteEscolar.Models;

namespace SistemaTransporteEscolar.Data
{
    public class AppDbContext : DbContext
    {
        // Ruta del archivo de base de datos SQLite (se crea junto al ejecutable)
        private static readonly string DbPath = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "TransporteEscolar.db");

        public DbSet<Estudiante> Estudiantes { get; set; }
        public DbSet<Ruta> Rutas { get; set; }
        public DbSet<Conductor> Conductores { get; set; }
        public DbSet<Vehiculo> Vehiculos { get; set; }

        protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
        {
            optionsBuilder.UseSqlite($"Data Source={DbPath}");
        }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            // Conductor 1 -- N Vehiculo
            modelBuilder.Entity<Vehiculo>()
                .HasOne(v => v.Conductor)
                .WithMany(c => c.Vehiculos)
                .HasForeignKey(v => v.ConductorId)
                .OnDelete(DeleteBehavior.SetNull);

            // Vehiculo 1 -- 1 Ruta
            modelBuilder.Entity<Ruta>()
                .HasOne(r => r.Vehiculo)
                .WithOne(v => v.Ruta)
                .HasForeignKey<Ruta>(r => r.VehiculoId)
                .OnDelete(DeleteBehavior.SetNull);

            // Ruta 1 -- N Estudiante
            modelBuilder.Entity<Estudiante>()
                .HasOne(e => e.Ruta)
                .WithMany(r => r.Estudiantes)
                .HasForeignKey(e => e.RutaId)
                .OnDelete(DeleteBehavior.SetNull);
        }
    }
}
