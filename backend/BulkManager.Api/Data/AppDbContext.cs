using BulkManager.Api.Domain;
using Microsoft.EntityFrameworkCore;

namespace BulkManager.Api.Data;

public class AppDbContext(DbContextOptions<AppDbContext> options) : DbContext(options)
{
    public DbSet<Negocio> Negocios => Set<Negocio>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<Negocio>(e =>
        {
            e.Property(n => n.Nombre).HasMaxLength(100).IsRequired();
            e.HasIndex(n => n.Nombre).IsUnique();
        });
    }
}