namespace BulkManager.Api.Domain;

public enum TipoMovimientoCaja
{
    SaldoInicial = 1,
    CobroVenta = 2,
    Retiro = 3,
    Aporte = 4,
    Ajuste = 5,
    TransferenciaEntrada = 6,
    TransferenciaSalida = 7,
    Anulacion = 8
}

public class MovimientoCaja
{
    public long Id { get; set; }
    public int NegocioId { get; set; }

    public int CuentaId { get; set; }
    public Cuenta Cuenta { get; set; } = null!;

    // Día en que ocurrió el hecho. CreadoEn es el momento en que se registró.
    public DateOnly Fecha { get; set; }

    public TipoMovimientoCaja Tipo { get; set; }

    // Positivo = entra dinero a la cuenta, negativo = sale. Nunca es cero.
    public decimal Monto { get; set; }

    // Solo en CobroVenta: el pago de venta que originó este movimiento.
    // Un pago tiene como máximo un movimiento.
    public int? PagoVentaId { get; set; }
    public PagoVenta? PagoVenta { get; set; }

    // Solo en las transferencias entre cuentas: las dos filas (salida y entrada)
    // comparten este código.
    public Guid? TransferenciaId { get; set; }

    // Solo en Anulacion: el movimiento que este revierte.
    public long? AnulaMovimientoId { get; set; }
    public MovimientoCaja? AnulaMovimiento { get; set; }

    // Obligatorio en los ajustes: por qué se corrigió el saldo
    public string? Motivo { get; set; }

    // Trazabilidad
    public string CreadoPorUsuarioId { get; set; } = string.Empty;
    public DateTime CreadoEn { get; set; } = DateTime.UtcNow;
}