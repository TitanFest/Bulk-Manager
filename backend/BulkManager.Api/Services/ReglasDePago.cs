namespace BulkManager.Api.Services;

public static class ReglasDePago
{
    // Valida los pagos que llegan al crear una venta.
    // Devuelve el mensaje de error, o null si todo está bien.
    public static string? Validar(decimal total, IReadOnlyList<decimal> montos, bool hayCliente)
    {
        if (montos.Any(m => m <= 0))
            return "Cada pago debe tener un monto mayor que cero.";

        var pagado = montos.Sum();

        if (pagado > total)
            return $"Los pagos ({pagado}) superan el total de la venta ({total}).";

        if (pagado < total && !hayCliente)
            return "Debes indicar un cliente cuando la venta queda con saldo pendiente.";

        return null;
    }
}