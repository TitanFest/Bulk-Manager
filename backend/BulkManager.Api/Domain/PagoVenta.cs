namespace BulkManager.Api.Domain;

public enum MetodoPago
{
    Efectivo = 1,
    Transferencia = 2,
    Otro = 3
}



public class PagoVenta
{
    public int Id { get; set; }
    public int NegocioId { get; set; }

    public int VentaId { get; set; }
    public Venta Venta { get; set; } = null!;

    // Día en que el cliente pagó
    public DateOnly Fecha { get; set; }

    // Siempre positivo. Un error se corrige anulando el pago, no editándolo.
    public decimal Monto { get; set; }

    public MetodoPago Metodo { get; set; } = MetodoPago.Efectivo;

    // Cuenta a la que entró el dinero. Nulo cuando el método es Otro (no entra dinero)
    // y en los pagos anteriores a las cuentas.
    public int? CuentaId { get; set; }
    public Cuenta? Cuenta { get; set; }
    public string? Notas { get; set; }

    // Un pago anulado no cuenta para el saldo
    public bool Anulado { get; set; }

    // Trazabilidad
    public string CreadoPorUsuarioId { get; set; } = string.Empty;
    public DateTime CreadoEn { get; set; } = DateTime.UtcNow;
}