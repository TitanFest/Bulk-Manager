using BulkManager.Domain.Entities;
using Microsoft.EntityFrameworkCore;

namespace BulkManager.Infrastructure;

public static class DbSeeder
{
    public static async Task SeedAsync(BulkDbContext db)
    {
        if (!await db.Products.AnyAsync())
        {
            db.Products.AddRange(
                new Product { Code = "CAM-001", Name = "Camiseta Bulk", Category = "Camisetas", Size = "M", Color = "Negro", SalePrice = 65000, LastCost = 30000, Stock = 12, MinimumStock = 3 },
                new Product { Code = "SHO-001", Name = "Short deportivo", Category = "Shorts", Size = "M", Color = "Gris", SalePrice = 55000, LastCost = 26000, Stock = 10, MinimumStock = 3 },
                new Product { Code = "TOP-001", Name = "Top deportivo", Category = "Tops", Size = "S", Color = "Negro", SalePrice = 48000, LastCost = 22000, Stock = 8, MinimumStock = 2 });
            await db.SaveChangesAsync();
        }

        if (!await db.Customers.AnyAsync())
        {
            db.Customers.Add(new Customer { Name = "Cliente mostrador", Phone = "", Notes = "Cliente genérico" });
            await db.SaveChangesAsync();
        }
    }
}
