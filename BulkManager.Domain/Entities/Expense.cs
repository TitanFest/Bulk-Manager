namespace BulkManager.Domain.Entities;

public class Expense
{
    public int Id { get; set; }
    public DateTime Date { get; set; } = DateTime.Now;
    public string Concept { get; set; } = "";
    public string Category { get; set; } = "";
    public decimal Amount { get; set; }
    public PaymentMethod PaymentMethod { get; set; } = PaymentMethod.Efectivo;
    public string Notes { get; set; } = "";
}
