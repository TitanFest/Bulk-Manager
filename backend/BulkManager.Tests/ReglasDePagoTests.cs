using BulkManager.Api.Services;

namespace BulkManager.Tests;

public class ReglasDePagoTests
{
    [Fact]
    public void Validar_PagoCompletoSinCliente_EsValido()
    {
        var error = ReglasDePago.Validar(50000m, new List<decimal> { 50000m }, hayCliente: false);

        Assert.Null(error);
    }

    [Fact]
    public void Validar_PagoParcialConCliente_EsValido()
    {
        var error = ReglasDePago.Validar(50000m, new List<decimal> { 20000m }, hayCliente: true);

        Assert.Null(error);
    }

    [Fact]
    public void Validar_PagoParcialSinCliente_DevuelveError()
    {
        var error = ReglasDePago.Validar(50000m, new List<decimal> { 20000m }, hayCliente: false);

        Assert.NotNull(error);
    }

    [Fact]
    public void Validar_SinPagosYSinCliente_DevuelveError()
    {
        // Venta fiada sin decir a quién: no hay a quién cobrarle
        var error = ReglasDePago.Validar(50000m, new List<decimal>(), hayCliente: false);

        Assert.NotNull(error);
    }

    [Fact]
    public void Validar_PagosQueSuperanElTotal_DevuelveError()
    {
        var error = ReglasDePago.Validar(50000m, new List<decimal> { 30000m, 25000m }, hayCliente: true);

        Assert.NotNull(error);
    }

    [Fact]
    public void Validar_VariosPagosQueSumanElTotal_EsValido()
    {
        // Mitad en efectivo y mitad por transferencia
        var error = ReglasDePago.Validar(50000m, new List<decimal> { 30000m, 20000m }, hayCliente: false);

        Assert.Null(error);
    }

    [Fact]
    public void Validar_MontoEnCero_DevuelveError()
    {
        var error = ReglasDePago.Validar(50000m, new List<decimal> { 0m, 50000m }, hayCliente: true);

        Assert.NotNull(error);
    }

    [Fact]
    public void Validar_MontoNegativo_DevuelveError()
    {
        var error = ReglasDePago.Validar(50000m, new List<decimal> { -1000m, 51000m }, hayCliente: true);

        Assert.NotNull(error);
    }
}