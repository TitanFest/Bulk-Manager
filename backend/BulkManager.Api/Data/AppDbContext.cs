using BulkManager.Api.Domain;
using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;

namespace BulkManager.Api.Data;

public class AppDbContext(DbContextOptions<AppDbContext> options)
    : IdentityDbContext<Usuario>(options)
{
    public DbSet<Negocio> Negocios => Set<Negocio>();
    public DbSet<Categoria> Categorias => Set<Categoria>();
    public DbSet<UsuarioNegocio> UsuariosNegocios => Set<UsuarioNegocio>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        // Obligatorio con Identity: configura sus tablas
        base.OnModelCreating(modelBuilder);

        modelBuilder.Entity<Usuario>(e =>
        {
            e.Property(u => u.NombreCompleto).HasMaxLength(150).IsRequired();
        });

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

        modelBuilder.Entity<UsuarioNegocio>(e =>
        {
            // Clave compuesta: un usuario solo puede tener un rol por negocio
            e.HasKey(un => new { un.UsuarioId, un.NegocioId });

            e.Property(un => un.Rol).HasConversion<string>().HasMaxLength(20);

            e.HasOne(un => un.Usuario)
                .WithMany()
                .HasForeignKey(un => un.UsuarioId)
                .OnDelete(DeleteBehavior.Cascade);

            e.HasOne(un => un.Negocio)
                .WithMany()
                .HasForeignKey(un => un.NegocioId)
                .OnDelete(DeleteBehavior.Restrict);
        });
    }
}