using BulkManager.Api.Domain;
using Microsoft.EntityFrameworkCore;

namespace BulkManager.Api.Data;

public class AppDbContext(DbContextOptions<AppDbContext> options) : DbContext(options)
{
    public DbSet<Negocio> Negocios => Set<Negocio>();
    public DbSet<Categoria> Categorias => Set<Categoria>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<Negocio>(e =>
        {
            e.Property(n => n.Nombre).HasMaxLength(100).IsRequired();
            e.HasIndex(n => n.Nombre).IsUnique();

            e.HasData(
                new Negocio { Id = 1, Nombre = "Bulk", Activo = true, CreadoEn = new DateTime(2026, 12, 8, 0, 0, 0, DateTimeKind.Utc) },
                new Negocio { Id = 2, Nombre = "Bulk Women", Activo = true, CreadoEn = new DateTime(2026, 12, 8, 0, 0, 0, DateTimeKind.Utc) }
            );
        });

        modelBuilder.Entity<Categoria>(e =>
        {
            e.Property(c => c.Nombre).HasMaxLength(100).IsRequired();

            // Un negocio no puede repetir el nombre de una categoría,
            // pero dos negocios distintos sí pueden tener la misma.
            e.HasIndex(c => new { c.NegocioId, c.Nombre }).IsUnique();

            e.HasOne(c => c.Negocio)
                .WithMany()
                .HasForeignKey(c => c.NegocioId)
                .OnDelete(DeleteBehavior.Restrict);
        });
    }
}