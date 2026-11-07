namespace BulkManager.Domain.Entities;

public class Purchase
{
    public int Id { get; set; }
    public DateTime Date { get; set; } = DateTime.Now;
    public int SupplierId { get; set; }
    public Supplier Supplier { get; set; } = null!;
    public decimal Total { get; set; }
    public PaymentMethod PaymentMethod { get; set; } = PaymentMethod.Efectivo;
    public string Notes { get; set; } = "";
    public ICollection<PurchaseDetail> Details { get; set; } = new List<PurchaseDetail>();
}
