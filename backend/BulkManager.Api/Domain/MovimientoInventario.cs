namespace BulkManager.Api.Domain;

public enum TipoMovimiento
{
    InventarioInicial = 1,
    EntradaCompra = 2,
    SalidaVenta = 3,
    Ajuste = 4,
    AnulacionCompra = 5,
    AnulacionVenta = 6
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

    // Solo en SalidaVenta: línea de venta a la que pertenece esta salida.
    // Una línea puede tener varias salidas (una por cada lote de donde salieron las prendas).
    public int? DetalleVentaId { get; set; }
    public DetalleVenta? DetalleVenta { get; set; }

    // Solo en SalidaVenta cuando la prenda sale del inventario inicial (que no tiene
    // línea de compra): el movimiento InventarioInicial de donde salió.
    public long? MovimientoOrigenId { get; set; }
    public MovimientoInventario? MovimientoOrigen { get; set; }

    public TipoMovimiento Tipo { get; set; }

    // Positivo = entra mercancía, negativo = sale
    public int Cantidad { get; set; }

    // Costo de cada prenda de este movimiento (foto):
    // - InventarioInicial: el costo, si lo conocen (nulo si no; nunca 0).
    // - SalidaVenta: el costo real del lote de origen (con domicilio), o nulo si se desconoce.
    public decimal? CostoUnitario { get; set; }

    // Solo en InventarioInicial, y opcional: proveedor de origen si lo saben.
    public int? ProveedorId { get; set; }
    public Proveedor? Proveedor { get; set; }

    // Obligatorio en los ajustes: por qué se corrigió el stock
    public string? Motivo { get; set; }

    // Trazabilidad
    public string CreadoPorUsuarioId { get; set; } = string.Empty;
    public DateTime CreadoEn { get; set; } = DateTime.UtcNow;
}