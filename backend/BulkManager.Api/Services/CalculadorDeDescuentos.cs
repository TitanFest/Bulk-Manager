using BulkManager.Api.Domain;

namespace BulkManager.Api.Services;

public static class CalculadorDeDescuentos
{
    // Precio de cada prenda después del descuento de la línea
    public static (decimal? Precio, string? Error) PrecioConDescuento(
        decimal lista, TipoDescuento tipo, decimal valor)
    {
        switch (tipo)
        {
            case TipoDescuento.Valor:
                if (valor < 0 || valor > lista)
                    return (null, "El descuento por valor no puede ser negativo ni mayor que el precio de lista.");
                return (lista - valor, null);

            case TipoDescuento.Porcentaje:
                if (valor < 0 || valor > 100)
                    return (null, "El porcentaje de descuento debe estar entre 0 y 100.");
                return (Math.Round(lista * (100 - valor) / 100, 0, MidpointRounding.AwayFromZero), null);

            default:
                return (lista, null);
        }
    }

    // Pesos de descuento sobre el total de la venta ("te dejo todo en tanto")
    public static (decimal? Descuento, string? Error) DescuentoTotal(
        decimal subtotal, TipoDescuento tipo, decimal valor)
    {
        switch (tipo)
        {
            case TipoDescuento.Valor:
                if (valor < 0 || valor > subtotal)
                    return (null, "El descuento del total no puede ser negativo ni mayor que el total de la venta.");
                return (valor, null);

            case TipoDescuento.Porcentaje:
                if (valor < 0 || valor > 100)
                    return (null, "El porcentaje del total debe estar entre 0 y 100.");
                return (Math.Round(subtotal * valor / 100, 0, MidpointRounding.AwayFromZero), null);

            default:
                return (0m, null);
        }
    }

    // Reparte el descuento entre las líneas en proporción a lo que vale cada una.
    // Cada línea toma la parte entera de su cuota exacta y los pesos sueltos se dan
    // de a uno a las líneas con mayor decimal, así la suma es exacta y ninguna
    // línea queda con descuento negativo ni mayor que su valor.
    public static List<decimal> Repartir(IReadOnlyList<decimal> totalesLinea, decimal descuentoTotal)
    {
        var n = totalesLinea.Count;
        if (n == 0) return new List<decimal>();

        var asignados = new decimal[n];
        var subtotal = totalesLinea.Sum();

        if (subtotal == 0)
        {
            asignados[n - 1] = descuentoTotal;
            return asignados.ToList();
        }

        // 1) Parte exacta de cada línea, redondeada hacia abajo
        var restos = new decimal[n];
        for (var i = 0; i < n; i++)
        {
            var exacto = descuentoTotal * totalesLinea[i] / subtotal;
            asignados[i] = Math.Floor(exacto);
            restos[i] = exacto - asignados[i];
        }

        // 2) Pesos que quedaron sueltos
        var sobrante = descuentoTotal - asignados.Sum();

        // 3) Se dan de a uno a las líneas con mayor decimal; en empate, a las últimas
        var orden = Enumerable.Range(0, n)
            .OrderByDescending(i => restos[i])
            .ThenByDescending(i => i)
            .ToList();

        foreach (var i in orden)
        {
            if (sobrante < 1) break;
            asignados[i] += 1;
            sobrante -= 1;
        }

        // 4) Si queda una fracción de peso (descuento con decimales), va a la primera del orden
        if (sobrante > 0) asignados[orden[0]] += sobrante;

        return asignados.ToList();
    }
}