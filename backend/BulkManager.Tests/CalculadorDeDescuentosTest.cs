using BulkManager.Api.Domain;
using BulkManager.Api.Services;

namespace BulkManager.Tests;

public class CalculadorDeDescuentosTests
{
    [Fact]
    public void PrecioConDescuento_PorValor_RestaDelPrecioDeLista()
    {
        var (precio, error) = CalculadorDeDescuentos.PrecioConDescuento(50000m, TipoDescuento.Valor, 5000m);

        Assert.Null(error);
        Assert.Equal(45000m, precio);
    }

    [Fact]
    public void PrecioConDescuento_PorPorcentaje_AplicaElPorcentaje()
    {
        // 7% de descuento sobre 50.000 = pagan el 93% = 46.500
        var (precio, error) = CalculadorDeDescuentos.PrecioConDescuento(50000m, TipoDescuento.Porcentaje, 7m);

        Assert.Null(error);
        Assert.Equal(46500m, precio);
    }

    [Fact]
    public void PrecioConDescuento_PorcentajeMayorA100_DevuelveError()
    {
        var (precio, error) = CalculadorDeDescuentos.PrecioConDescuento(50000m, TipoDescuento.Porcentaje, 101m);

        Assert.Null(precio);
        Assert.NotNull(error);
    }

    [Fact]
    public void Repartir_SumaExactamenteElDescuentoTotal()
    {
        // Tres líneas de 10.000 y 1.000 de descuento: 333 + 333 + 334
        var repartos = CalculadorDeDescuentos.Repartir(new List<decimal> { 10000m, 10000m, 10000m }, 1000m);

        Assert.Equal(new[] { 333m, 333m, 334m }, repartos);
        Assert.Equal(1000m, repartos.Sum());
    }

    [Fact]
    public void Repartir_ConLineasPequenas_NoDebeDarDescuentoNegativo()
    {
        // El caso límite de PROGRESS.md: líneas de 3, 3, 3 y 1 con descuento de 5
        var repartos = CalculadorDeDescuentos.Repartir(new List<decimal> { 3m, 3m, 3m, 1m }, 5m);

        Assert.All(repartos, d => Assert.True(d >= 0, $"Descuento negativo: {d}"));
    }
}