using BulkManager.Api.Domain;

namespace BulkManager.Api.Services;

public record MovimientoManual(
    TipoMovimientoCaja Tipo, int CuentaId, DateOnly Fecha, decimal Monto, string? Motivo);

public static class ReglasDeMovimientoManual
{
    // El monto que se guarda: los retiros salen (negativo), los aportes entran (positivo).
    // En un ajuste el monto ya viene con su signo: positivo si sobra dinero, negativo si falta.
    public static decimal MontoConSigno(TipoMovimientoCaja tipo, decimal monto) =>
        tipo == TipoMovimientoCaja.Retiro ? -monto : monto;

    // Devuelve el mensaje de error, o null si el movimiento es válido.
    public static string? Validar(
        MovimientoManual mov,
        DateOnly hoy,
        DateOnly? fechaApertura,
        decimal saldoCuenta,
        IReadOnlyList<Cuenta> cuentasDelNegocio)
    {
        if (mov.Tipo is not (TipoMovimientoCaja.Aporte or TipoMovimientoCaja.Retiro or TipoMovimientoCaja.Ajuste))
            return "Este tipo de movimiento no se puede registrar manualmente.";

        if (fechaApertura is null)
            return "Abre la caja antes de registrar movimientos (puedes empezar en cero).";

        if (mov.Monto == 0)
            return "El monto no puede ser cero.";

        if (mov.Tipo != TipoMovimientoCaja.Ajuste && mov.Monto < 0)
            return "El monto debe ser mayor que cero.";

        if (mov.Fecha == default)
            return "La fecha es obligatoria.";

        if (mov.Fecha > hoy)
            return "La fecha no puede ser futura.";

        if (mov.Fecha < fechaApertura.Value)
            return $"La fecha no puede ser anterior a la apertura de la caja ({fechaApertura.Value:yyyy-MM-dd}).";

        var cuenta = cuentasDelNegocio.FirstOrDefault(c => c.Id == mov.CuentaId);
        if (cuenta is null)
            return "La cuenta no existe en este negocio.";
        if (!cuenta.Activa)
            return "La cuenta está desactivada.";

        if (mov.Tipo == TipoMovimientoCaja.Ajuste && string.IsNullOrWhiteSpace(mov.Motivo))
            return "Un ajuste debe llevar un motivo.";

        var montoFirmado = MontoConSigno(mov.Tipo, mov.Monto);
        if (saldoCuenta + montoFirmado < 0)
            return $"La cuenta \"{cuenta.Nombre}\" solo tiene {saldoCuenta}: no puede quedar en negativo.";

        return null;
    }
}