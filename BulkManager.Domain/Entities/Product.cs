namespace BulkManager.Domain.Entities;

public class Product
{
    public int Id { get; set; }
    public string Code { get; set; } = "";
    public string Name { get; set; } = "";
    public string Category { get; set; } = "";
    public string Size { get; set; } = "";
    public string Color { get; set; } = "";
    public decimal SalePrice { get; set; }
    public decimal LastCost { get; set; }
    public int Stock { get; set; }
    public int MinimumStock { get; set; } = 1;
    public bool Active { get; set; } = true;

    public int? DefaultSupplierId { get; set; }
    public Supplier? DefaultSupplier { get; set; }

    public ICollection<SaleDetail> SaleDetails { get; set; } = new List<SaleDetail>();
    public ICollection<PurchaseDetail> PurchaseDetails { get; set; } = new List<PurchaseDetail>();
}
