namespace BulkManager.Api.Domain;

public enum TipoCuenta
{
    Efectivo = 1,
    Digital = 2
}

public class Cuenta
{
    public int Id { get; set; }
    public int NegocioId { get; set; }
    public Negocio Negocio { get; set; } = null!;

    // "Efectivo", "Nequi", "Bancolombia"... Único dentro del negocio.
    public string Nombre { get; set; } = string.Empty;

    // Efectivo: dinero físico. Digital: bancos, billeteras, datáfono.
    public TipoCuenta Tipo { get; set; }

    // Una cuenta que ya no se usa se desactiva, no se borra: conserva su historial.
    public bool Activa { get; set; } = true;

    public DateTime CreadoEn { get; set; } = DateTime.UtcNow;
}