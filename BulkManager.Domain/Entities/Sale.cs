namespace BulkManager.Domain.Entities;

public class Sale
{
    public int Id { get; set; }
    public DateTime Date { get; set; } = DateTime.Now;
    public int? CustomerId { get; set; }
    public Customer? Customer { get; set; }
    public PaymentMethod PaymentMethod { get; set; }
    public decimal Total { get; set; }
    public decimal AmountPaid { get; set; }
    public string Notes { get; set; } = "";

    public ICollection<SaleDetail> Details { get; set; } = new List<SaleDetail>();
    public decimal Balance => Math.Max(0, Total - AmountPaid);
}
