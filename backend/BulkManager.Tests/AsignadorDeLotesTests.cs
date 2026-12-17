using BulkManager.Api.Services;

namespace BulkManager.Tests;

public class AsignadorDeLotesTests
{
    [Fact]
    public void Asignar_ConVariosLotes_TomaPrimeroDelMasAntiguo()
    {
        // Arrange: tres lotes, ya ordenados del más antiguo al más nuevo
        var lotes = new List<Lote>
        {
            new() { DetalleCompraId = 1, Orden = new DateTime(2026, 1, 1), Costo = 10000m, Quedan = 5 },
            new() { DetalleCompraId = 2, Orden = new DateTime(2026, 2, 1), Costo = 12000m, Quedan = 5 },
            new() { DetalleCompraId = 3, Orden = new DateTime(2026, 3, 1), Costo = 15000m, Quedan = 5 },
        };

        // Act: vendemos 8 prendas
        var porciones = AsignadorDeLotes.Asignar(lotes, 8);

        // Assert
        Assert.NotNull(porciones);
        Assert.Equal(2, porciones.Count);

        Assert.Equal(1, porciones[0].DetalleCompraId);
        Assert.Equal(5, porciones[0].Cantidad);
        Assert.Equal(10000m, porciones[0].Costo);

        Assert.Equal(2, porciones[1].DetalleCompraId);
        Assert.Equal(3, porciones[1].Cantidad);
        Assert.Equal(12000m, porciones[1].Costo);
    }

    [Fact]
    public void Asignar_ConStockInsuficiente_DevuelveNull()
    {
        var lotes = new List<Lote>
        {
            new() { DetalleCompraId = 1, Orden = new DateTime(2026, 1, 1), Costo = 10000m, Quedan = 5 },
            new() { DetalleCompraId = 2, Orden = new DateTime(2026, 2, 1), Costo = 12000m, Quedan = 5 },
        };

        // Hay 10 en total y se piden 11
        var porciones = AsignadorDeLotes.Asignar(lotes, 11);

        Assert.Null(porciones);
    }

    [Fact]
    public void Asignar_ConCantidadExacta_VaciaLosLotesYDevuelveTodasLasPorciones()
    {
        var lotes = new List<Lote>
        {
            new() { DetalleCompraId = 1, Orden = new DateTime(2026, 1, 1), Costo = 10000m, Quedan = 5 },
            new() { DetalleCompraId = 2, Orden = new DateTime(2026, 2, 1), Costo = 12000m, Quedan = 5 },
        };

        // Se piden exactamente las 10 que hay
        var porciones = AsignadorDeLotes.Asignar(lotes, 10);

        Assert.NotNull(porciones);
        Assert.Equal(2, porciones.Count);
        Assert.Equal(5, porciones[0].Cantidad);
        Assert.Equal(5, porciones[1].Cantidad);
        Assert.All(lotes, l => Assert.Equal(0, l.Quedan));
    }

    [Fact]
    public void Repartir_ConLineasPequenas_SumaExactoYNingunaLineaExcedeSuValor()
    {
        var totales = new List<decimal> { 3m, 3m, 3m, 1m };

        var repartos = CalculadorDeDescuentos.Repartir(totales, 5m);

        Assert.Equal(5m, repartos.Sum());
        for (var i = 0; i < totales.Count; i++)
            Assert.True(repartos[i] <= totales[i], $"La línea {i} recibió {repartos[i]} y solo vale {totales[i]}");
    }
}