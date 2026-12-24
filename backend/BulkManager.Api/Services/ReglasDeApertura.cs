using BulkManager.Api.Domain;

namespace BulkManager.Api.Services;

public record SaldoApertura(int CuentaId, decimal Monto);

public static class ReglasDeApertura
{
    // Valida la declaración de saldos iniciales de un negocio.
    // Devuelve el mensaje de error, o null si todo está bien.
    public static string? Validar(
        DateOnly fecha,
        DateOnly hoy,
        bool yaAbierta,
        IReadOnlyList<SaldoApertura> saldos,
        IReadOnlyList<Cuenta> cuentasDelNegocio)
    {
        if (yaAbierta)
            return "La caja de este negocio ya fue abierta. Si hay una diferencia, corrígela con un ajuste.";

        if (fecha == default)
            return "La fecha de apertura es obligatoria.";

        if (fecha > hoy)
            return "La fecha de apertura no puede ser futura.";

        if (saldos.Any(s => s.Monto < 0))
            return "Los saldos no pueden ser negativos.";

        if (saldos.GroupBy(s => s.CuentaId).Any(g => g.Count() > 1))
            return "Una cuenta aparece más de una vez.";

        foreach (var saldo in saldos)
        {
            var cuenta = cuentasDelNegocio.FirstOrDefault(c => c.Id == saldo.CuentaId);
            if (cuenta is null)
                return $"La cuenta {saldo.CuentaId} no existe en este negocio.";
            if (!cuenta.Activa)
                return $"La cuenta \"{cuenta.Nombre}\" está desactivada.";
        }

        return null;
    }
}