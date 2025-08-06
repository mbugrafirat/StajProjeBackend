using Microsoft.EntityFrameworkCore;
using StajProje.Models;

namespace StajProje.Data
{
    public class AppDbContext : DbContext
    {
        public AppDbContext(DbContextOptions<AppDbContext> options) : base(options) { }

        public DbSet<Point> Points { get; set; }
        public DbSet<Polygon> Polygons { get; set; }
        public DbSet<Line> Lines { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            modelBuilder.Entity<Point>().ToTable("Points");
            modelBuilder.Entity<Polygon>().ToTable("Polygons");
            modelBuilder.Entity<Line>().ToTable("Lines");

            // PostGIS extension'ını etkinleştir
            modelBuilder.HasPostgresExtension("postgis");

            // Geometry column için konfigürasyonlar
            modelBuilder.Entity<Point>()
                .Property(p => p.Geometry)
                .HasColumnType("geometry");

            modelBuilder.Entity<Polygon>()
                .Property(p => p.Geometry)
                .HasColumnType("geometry");

            modelBuilder.Entity<Line>()
                .Property(l => l.Geometry)
                .HasColumnType("geometry");
        }
    }
}
