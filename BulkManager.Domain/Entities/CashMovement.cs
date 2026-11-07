namespace BulkManager.Domain.Entities;

public class CashMovement
{
    public int Id { get; set; }
    public DateTime Date { get; set; } = DateTime.Now;
    public CashMovementType Type { get; set; }
    public string Concept { get; set; } = "";
    public decimal Amount { get; set; }
    public bool IsIncome { get; set; }
    public string? Reference { get; set; }
    public string? Notes { get; set; }
}
