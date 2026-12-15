namespace BulkManager.Api.Domain;

public enum EstadoVenta
{
    Registrada = 1,
    Anulada = 2   // corrección de un error: devuelve el stock; no se borra
}

public class Venta
{
    public int Id { get; set; }
    public int NegocioId { get; set; }

    // Opcional en una venta normal; obligatorio cuando quede saldo pendiente
    // (esa regla la valida el controlador, que llegará con los pagos).
    public int? ClienteId { get; set; }
    public Cliente? Cliente { get; set; }

    // Día en que se hizo la venta
    public DateOnly Fecha { get; set; }

    // Descuento sobre el total de la venta ("te dejo todo en tanto").
    // Si es Valor: pesos del total; si es Porcentaje: 0 a 100 sobre el subtotal.
    public TipoDescuento TipoDescuento { get; set; } = TipoDescuento.Ninguno;
    public decimal ValorDescuento { get; set; }
    public string? MotivoDescuento { get; set; }

    public string? Notas { get; set; }
    public EstadoVenta Estado { get; set; } = EstadoVenta.Registrada;

    // Trazabilidad: quién registró la venta y cuándo
    public string CreadoPorUsuarioId { get; set; } = string.Empty;
    public DateTime CreadoEn { get; set; } = DateTime.UtcNow;

    public List<DetalleVenta> Detalles { get; set; } = [];
}