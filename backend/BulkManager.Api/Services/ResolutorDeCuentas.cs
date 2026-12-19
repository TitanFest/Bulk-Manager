using BulkManager.Api.Domain;

namespace BulkManager.Api.Services;

public static class ResolutorDeCuentas
{
    // Decide a qué cuenta entra un pago. Recibe las cuentas del negocio (activas o no).
    // Devuelve la cuenta (nula si el pago no entra dinero) o el mensaje de error.
    public static (int? CuentaId, string? Error) Resolver(
        MetodoPago metodo, int? cuentaId, IReadOnlyList<Cuenta> cuentasDelNegocio)
    {
        if (metodo == MetodoPago.Otro)
        {
            if (cuentaId is not null)
                return (null, "Un pago \"Otro\" no entra a ninguna cuenta.");
            return (null, null);
        }

        var tipo = metodo == MetodoPago.Efectivo ? TipoCuenta.Efectivo : TipoCuenta.Digital;
        var nombreMetodo = metodo == MetodoPago.Efectivo ? "efectivo" : "transferencia";

        if (cuentaId is not null)
        {
            var cuenta = cuentasDelNegocio.FirstOrDefault(c => c.Id == cuentaId);
            if (cuenta is null)
                return (null, "La cuenta no existe en este negocio.");
            if (!cuenta.Activa)
                return (null, "La cuenta está desactivada.");
            if (cuenta.Tipo != tipo)
                return (null, $"Un pago en {nombreMetodo} debe ir a una cuenta de tipo {tipo}.");
            return (cuenta.Id, null);
        }

        var activasDelTipo = cuentasDelNegocio.Where(c => c.Activa && c.Tipo == tipo).ToList();

        if (activasDelTipo.Count == 0)
            return (null, $"No hay una cuenta activa de tipo {tipo}. Crea una antes de registrar este pago.");
        if (activasDelTipo.Count > 1)
            return (null, $"Hay varias cuentas de tipo {tipo}: indica a cuál entró el pago.");

        return (activasDelTipo[0].Id, null);
    }
}