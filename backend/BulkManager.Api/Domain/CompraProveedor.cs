namespace BulkManager.Api.Domain;

public enum EstadoCompra
{
    Registrada = 1,
    Anulada = 2
}

public class CompraProveedor
{
    public int Id { get; set; }
    public int NegocioId { get; set; }

    public int ProveedorId { get; set; }
    public Proveedor Proveedor { get; set; } = null!;

    public DateOnly Fecha { get; set; }
    public string? Notas { get; set; }
    public EstadoCompra Estado { get; set; } = EstadoCompra.Registrada;

    // Trazabilidad: quién registró la compra y cuándo
    public string CreadoPorUsuarioId { get; set; } = string.Empty;
    public DateTime CreadoEn { get; set; } = DateTime.UtcNow;

    public List<DetalleCompra> Detalles { get; set; } = [];
}