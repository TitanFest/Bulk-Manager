using BulkManager.Api.Domain;
using BulkManager.Api.Services;

namespace BulkManager.Tests;

public class ResolutorDeCuentasTests
{
    private static Cuenta Efectivo(int id) =>
        new() { Id = id, Nombre = "Efectivo", Tipo = TipoCuenta.Efectivo, Activa = true };

    private static Cuenta Digital(int id, string nombre, bool activa = true) =>
        new() { Id = id, Nombre = nombre, Tipo = TipoCuenta.Digital, Activa = activa };

    [Fact]
    public void Efectivo_SinCuentaIndicada_UsaLaUnicaDeEfectivo()
    {
        var cuentas = new List<Cuenta> { Efectivo(1), Digital(2, "Nequi") };

        var (cuentaId, error) = ResolutorDeCuentas.Resolver(MetodoPago.Efectivo, null, cuentas);

        Assert.Null(error);
        Assert.Equal(1, cuentaId);
    }

    [Fact]
    public void Transferencia_ConUnaSolaDigital_UsaEsa()
    {
        var cuentas = new List<Cuenta> { Efectivo(1), Digital(2, "Nequi") };

        var (cuentaId, error) = ResolutorDeCuentas.Resolver(MetodoPago.Transferencia, null, cuentas);

        Assert.Null(error);
        Assert.Equal(2, cuentaId);
    }

    [Fact]
    public void Transferencia_ConVariasDigitalesSinIndicar_DevuelveError()
    {
        var cuentas = new List<Cuenta> { Efectivo(1), Digital(2, "Nequi"), Digital(3, "Bancolombia") };

        var (cuentaId, error) = ResolutorDeCuentas.Resolver(MetodoPago.Transferencia, null, cuentas);

        Assert.Null(cuentaId);
        Assert.NotNull(error);
    }

    [Fact]
    public void Transferencia_ConVariasDigitalesYUnaIndicada_UsaLaIndicada()
    {
        var cuentas = new List<Cuenta> { Efectivo(1), Digital(2, "Nequi"), Digital(3, "Bancolombia") };

        var (cuentaId, error) = ResolutorDeCuentas.Resolver(MetodoPago.Transferencia, 3, cuentas);

        Assert.Null(error);
        Assert.Equal(3, cuentaId);
    }

    [Fact]
    public void Transferencia_SinCuentasDigitales_DevuelveError()
    {
        var cuentas = new List<Cuenta> { Efectivo(1) };

        var (cuentaId, error) = ResolutorDeCuentas.Resolver(MetodoPago.Transferencia, null, cuentas);

        Assert.Null(cuentaId);
        Assert.NotNull(error);
    }

    [Fact]
    public void Transferencia_AUnaCuentaDeEfectivo_DevuelveError()
    {
        var cuentas = new List<Cuenta> { Efectivo(1), Digital(2, "Nequi") };

        var (cuentaId, error) = ResolutorDeCuentas.Resolver(MetodoPago.Transferencia, 1, cuentas);

        Assert.Null(cuentaId);
        Assert.NotNull(error);
    }

    [Fact]
    public void CuentaIndicadaDesactivada_DevuelveError()
    {
        var cuentas = new List<Cuenta> { Efectivo(1), Digital(2, "Nequi", activa: false) };

        var (cuentaId, error) = ResolutorDeCuentas.Resolver(MetodoPago.Transferencia, 2, cuentas);

        Assert.Null(cuentaId);
        Assert.NotNull(error);
    }

    [Fact]
    public void CuentaIndicadaInexistente_DevuelveError()
    {
        var cuentas = new List<Cuenta> { Efectivo(1) };

        var (cuentaId, error) = ResolutorDeCuentas.Resolver(MetodoPago.Efectivo, 99, cuentas);

        Assert.Null(cuentaId);
        Assert.NotNull(error);
    }

    [Fact]
    public void Transferencia_IgnoraLasDigitalesDesactivadas()
    {
        // Nequi quedó desactivada: la única activa es Bancolombia, y se usa sola
        var cuentas = new List<Cuenta>
        {
            Efectivo(1),
            Digital(2, "Nequi", activa: false),
            Digital(3, "Bancolombia")
        };

        var (cuentaId, error) = ResolutorDeCuentas.Resolver(MetodoPago.Transferencia, null, cuentas);

        Assert.Null(error);
        Assert.Equal(3, cuentaId);
    }

    [Fact]
    public void Otro_SinCuenta_NoEntraDinero()
    {
        var cuentas = new List<Cuenta> { Efectivo(1) };

        var (cuentaId, error) = ResolutorDeCuentas.Resolver(MetodoPago.Otro, null, cuentas);

        Assert.Null(error);
        Assert.Null(cuentaId);
    }

    [Fact]
    public void Otro_ConCuenta_DevuelveError()
    {
        var cuentas = new List<Cuenta> { Efectivo(1) };

        var (cuentaId, error) = ResolutorDeCuentas.Resolver(MetodoPago.Otro, 1, cuentas);

        Assert.Null(cuentaId);
        Assert.NotNull(error);
    }
}