namespace BulkManager.Api.Domain;

public class Proveedor
{
    public int Id { get; set; }
    public int NegocioId { get; set; }
    public Negocio Negocio { get; set; } = null!;
    public string Nombre { get; set; } = string.Empty;
    public string? Telefono { get; set; }
    public string? Notas { get; set; }
    public bool Activo { get; set; } = true;
    public DateTime CreadoEn { get; set; } = DateTime.UtcNow;
}