namespace BulkManager.Domain.Entities;

public class Supplier
{
    public int Id { get; set; }
    public string Name { get; set; } = "";
    public string Phone { get; set; } = "";
    public string Contact { get; set; } = "";
    public string Notes { get; set; } = "";
    public bool Active { get; set; } = true;
    public ICollection<Purchase> Purchases { get; set; } = new List<Purchase>();
}
