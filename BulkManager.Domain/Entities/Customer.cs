namespace BulkManager.Domain.Entities;

public class Customer
{
    public int Id { get; set; }
    public string Name { get; set; } = "";
    public string Phone { get; set; } = "";
    public string Notes { get; set; } = "";
    public bool Active { get; set; } = true;
    public ICollection<Sale> Sales { get; set; } = new List<Sale>();
}
