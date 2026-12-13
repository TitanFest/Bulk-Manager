namespace BulkManager.Api.Domain;

public enum TipoMovimiento
{
    InventarioInicial = 1,
    EntradaCompra = 2,
    SalidaVenta = 3,
    Ajuste = 4,
    AnulacionCompra = 5
}

public class MovimientoInventario
{
    public long Id { get; set; }
    public int NegocioId { get; set; }

    public int VarianteProductoId { get; set; }
    public VarianteProducto VarianteProducto { get; set; } = null!;

    // Lote de origen cuando la mercancía viene de una compra registrada.
    // Es nulo en el inventario inicial y en los ajustes.
    public int? DetalleCompraId { get; set; }
    public DetalleCompra? DetalleCompra { get; set; }

    public TipoMovimiento Tipo { get; set; }

    // Positivo = entra mercancía, negativo = sale
    public int Cantidad { get; set; }

    // Solo para el inventario inicial, y ambos opcionales:
    // si lo saben, lo anotan; si no, quedan nulos (nunca 0).
    public decimal? CostoUnitario { get; set; }
    public int? ProveedorId { get; set; }
    public Proveedor? Proveedor { get; set; }

    // Obligatorio en los ajustes: por qué se corrigió el stock
    public string? Motivo { get; set; }

    // Trazabilidad
    public string CreadoPorUsuarioId { get; set; } = string.Empty;
    public DateTime CreadoEn { get; set; } = DateTime.UtcNow;
}