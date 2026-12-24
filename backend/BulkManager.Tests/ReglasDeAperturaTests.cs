using BulkManager.Api.Domain;
using BulkManager.Api.Services;

namespace BulkManager.Tests;

public class ReglasDeAperturaTests
{
    private static readonly DateOnly Hoy = new(2026, 12, 24);

    private static readonly List<Cuenta> Cuentas = new()
    {
        new() { Id = 1, Nombre = "Efectivo", Tipo = TipoCuenta.Efectivo, Activa = true },
        new() { Id = 2, Nombre = "Nequi", Tipo = TipoCuenta.Digital, Activa = true },
        new() { Id = 3, Nombre = "Daviplata", Tipo = TipoCuenta.Digital, Activa = false }
    };

    private static string? Validar(
        DateOnly? fecha = null,
        bool yaAbierta = false,
        params SaldoApertura[] saldos) =>
        ReglasDeApertura.Validar(fecha ?? Hoy, Hoy, yaAbierta, saldos, Cuentas);

    [Fact]
    public void ConSaldosCorrectos_EsValida()
    {
        var error = Validar(saldos: new[] { new SaldoApertura(1, 300000m), new SaldoApertura(2, 1200000m) });

        Assert.Null(error);
    }

    [Fact]
    public void SinNingunSaldo_EsValida()
    {
        // Se puede abrir la caja en cero
        var error = Validar();

        Assert.Null(error);
    }

    [Fact]
    public void ConSaldoEnCero_EsValida()
    {
        var error = Validar(saldos: new[] { new SaldoApertura(1, 0m) });

        Assert.Null(error);
    }

    [Fact]
    public void ConFechaDeHoy_EsValida()
    {
        var error = Validar(fecha: Hoy, saldos: new[] { new SaldoApertura(1, 1000m) });

        Assert.Null(error);
    }

    [Fact]
    public void ConFechaAnterior_EsValida()
    {
        // Pueden abrir la caja con fecha de ayer, por ejemplo
        var error = Validar(fecha: new DateOnly(2026, 12, 20), saldos: new[] { new SaldoApertura(1, 1000m) });

        Assert.Null(error);
    }

    [Fact]
    public void ConFechaFutura_DevuelveError()
    {
        var error = Validar(fecha: new DateOnly(2026, 12, 25));

        Assert.NotNull(error);
    }

    [Fact]
    public void SiYaEstabaAbierta_DevuelveError()
    {
        var error = Validar(yaAbierta: true, saldos: new[] { new SaldoApertura(1, 1000m) });

        Assert.NotNull(error);
    }

    [Fact]
    public void ConSaldoNegativo_DevuelveError()
    {
        var error = Validar(saldos: new[] { new SaldoApertura(1, -1m) });

        Assert.NotNull(error);
    }

    [Fact]
    public void ConLaMismaCuentaRepetida_DevuelveError()
    {
        var error = Validar(saldos: new[] { new SaldoApertura(1, 1000m), new SaldoApertura(1, 2000m) });

        Assert.NotNull(error);
    }

    [Fact]
    public void ConCuentaInexistente_DevuelveError()
    {
        var error = Validar(saldos: new[] { new SaldoApertura(99, 1000m) });

        Assert.NotNull(error);
    }

    [Fact]
    public void ConCuentaDesactivada_DevuelveError()
    {
        var error = Validar(saldos: new[] { new SaldoApertura(3, 1000m) });

        Assert.NotNull(error);
    }
}