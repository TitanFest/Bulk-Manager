namespace BulkManager.Api.Domain;

public class Cliente
{
    public int Id { get; set; }
    public int NegocioId { get; set; }
    public Negocio Negocio { get; set; } = null!;
    public string Nombre { get; set; } = string.Empty;

    // Cédula, NIT u otro documento. Opcional; si existe, es único dentro del negocio.
    public string? Documento { get; set; }

    public string? Telefono { get; set; }
    public string? Notas { get; set; }
    public bool Activo { get; set; } = true;
    public DateTime CreadoEn { get; set; } = DateTime.UtcNow;
}