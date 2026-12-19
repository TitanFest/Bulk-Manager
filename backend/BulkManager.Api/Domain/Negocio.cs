namespace BulkManager.Api.Domain;

public class Negocio
{
    public int Id { get; set; }
    public string Nombre { get; set; } = string.Empty;
    public bool Activo { get; set; } = true;

    // Día en que los dueños declararon cuánto dinero tenían (saldo inicial de caja).
    // Es nulo mientras la caja no se ha abierto.
    public DateOnly? FechaAperturaCaja { get; set; }
    public DateTime CreadoEn { get; set; } = DateTime.UtcNow;
}