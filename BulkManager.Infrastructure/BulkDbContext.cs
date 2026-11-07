using BulkManager.Domain.Entities;
using Microsoft.EntityFrameworkCore;

namespace BulkManager.Infrastructure;

public class BulkDbContext : DbContext
{
    public DbSet<Product> Products => Set<Product>();
    public DbSet<Customer> Customers => Set<Customer>();
    public DbSet<Supplier> Suppliers => Set<Supplier>();
    public DbSet<Sale> Sales => Set<Sale>();
    public DbSet<SaleDetail> SaleDetails => Set<SaleDetail>();
    public DbSet<Purchase> Purchases => Set<Purchase>();
    public DbSet<PurchaseDetail> PurchaseDetails => Set<PurchaseDetail>();
    public DbSet<Expense> Expenses => Set<Expense>();
    public DbSet<CashMovement> CashMovements => Set<CashMovement>();

    private readonly string _dbPath;

    public BulkDbContext(string dbPath)
    {
        _dbPath = dbPath;
    }

    protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
        => optionsBuilder.UseSqlite($"Data Source={_dbPath}");

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<Product>().HasIndex(x => x.Code).IsUnique();
        modelBuilder.Entity<Product>().Property(x => x.SalePrice).HasPrecision(18, 2);
        modelBuilder.Entity<Product>().Property(x => x.LastCost).HasPrecision(18, 2);
        modelBuilder.Entity<Sale>().Property(x => x.Total).HasPrecision(18, 2);
        modelBuilder.Entity<Sale>().Property(x => x.AmountPaid).HasPrecision(18, 2);
        modelBuilder.Entity<SaleDetail>().Property(x => x.UnitPrice).HasPrecision(18, 2);
        modelBuilder.Entity<SaleDetail>().Property(x => x.UnitCost).HasPrecision(18, 2);
        modelBuilder.Entity<Purchase>().Property(x => x.Total).HasPrecision(18, 2);
        modelBuilder.Entity<PurchaseDetail>().Property(x => x.UnitCost).HasPrecision(18, 2);
        modelBuilder.Entity<Expense>().Property(x => x.Amount).HasPrecision(18, 2);
        modelBuilder.Entity<CashMovement>().Property(x => x.Amount).HasPrecision(18, 2);

        modelBuilder.Entity<Product>()
            .HasOne(x => x.DefaultSupplier)
            .WithMany()
            .HasForeignKey(x => x.DefaultSupplierId)
            .OnDelete(DeleteBehavior.SetNull);

        modelBuilder.Entity<Sale>()
            .HasOne(x => x.Customer)
            .WithMany(x => x.Sales)
            .HasForeignKey(x => x.CustomerId)
            .OnDelete(DeleteBehavior.SetNull);

        modelBuilder.Entity<Purchase>()
            .HasOne(x => x.Supplier)
            .WithMany(x => x.Purchases)
            .HasForeignKey(x => x.SupplierId)
            .OnDelete(DeleteBehavior.Restrict);

        modelBuilder.Entity<SaleDetail>()
            .HasOne(x => x.Product).WithMany(x => x.SaleDetails)
            .HasForeignKey(x => x.ProductId).OnDelete(DeleteBehavior.Restrict);

        modelBuilder.Entity<PurchaseDetail>()
            .HasOne(x => x.Product).WithMany(x => x.PurchaseDetails)
            .HasForeignKey(x => x.ProductId).OnDelete(DeleteBehavior.Restrict);
    }
}
