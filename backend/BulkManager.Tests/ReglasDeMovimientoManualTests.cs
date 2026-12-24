using BulkManager.Api.Domain;
using BulkManager.Api.Services;

namespace BulkManager.Tests;

public class ReglasDeMovimientoManualTests
{
    private static readonly DateOnly Hoy = new(2026, 12, 24);
    private static readonly DateOnly Apertura = new(2026, 12, 20);

    private static readonly List<Cuenta> Cuentas = new()
    {
        new() { Id = 1, Nombre = "Efectivo", Tipo = TipoCuenta.Efectivo, Activa = true },
        new() { Id = 2, Nombre = "Nequi", Tipo = TipoCuenta.Digital, Activa = true },
        new() { Id = 3, Nombre = "Daviplata", Tipo = TipoCuenta.Digital, Activa = false }
    };

    private static string? Validar(
        TipoMovimientoCaja tipo,
        decimal monto,
        int cuentaId = 1,
        DateOnly? fecha = null,
        string? motivo = null,
        bool cajaAbierta = true,
        decimal saldo = 1_000_000m)
    {
        var mov = new MovimientoManual(tipo, cuentaId, fecha ?? Hoy, monto, motivo);
        return ReglasDeMovimientoManual.Validar(mov, Hoy, cajaAbierta ? Apertura : null, saldo, Cuentas);
    }

    [Fact]
    public void Aporte_Correcto_EsValido()
    {
        Assert.Null(Validar(TipoMovimientoCaja.Aporte, 200000m));
    }

    [Fact]
    public void Retiro_Correcto_EsValido()
    {
        Assert.Null(Validar(TipoMovimientoCaja.Retiro, 50000m));
    }

    [Fact]
    public void AjustePositivoConMotivo_EsValido()
    {
        Assert.Null(Validar(TipoMovimientoCaja.Ajuste, 5000m, motivo: "Sobraron 5.000 en el arqueo"));
    }

    [Fact]
    public void AjusteNegativoConMotivo_EsValido()
    {
        Assert.Null(Validar(TipoMovimientoCaja.Ajuste, -5000m, motivo: "Faltaron 5.000 en el arqueo"));
    }

    [Fact]
    public void SinCajaAbierta_DevuelveError()
    {
        Assert.NotNull(Validar(TipoMovimientoCaja.Aporte, 1000m, cajaAbierta: false));
    }

    [Theory]
    [InlineData(TipoMovimientoCaja.SaldoInicial)]
    [InlineData(TipoMovimientoCaja.CobroVenta)]
    [InlineData(TipoMovimientoCaja.Anulacion)]
    public void TipoNoPermitido_DevuelveError(TipoMovimientoCaja tipo)
    {
        Assert.NotNull(Validar(tipo, 1000m));
    }

    [Fact]
    public void MontoCero_DevuelveError()
    {
        Assert.NotNull(Validar(TipoMovimientoCaja.Aporte, 0m));
    }

    [Fact]
    public void AporteConMontoNegativo_DevuelveError()
    {
        Assert.NotNull(Validar(TipoMovimientoCaja.Aporte, -1000m));
    }

    [Fact]
    public void RetiroConMontoNegativo_DevuelveError()
    {
        // El retiro se manda en positivo; el sistema es quien le pone el signo
        Assert.NotNull(Validar(TipoMovimientoCaja.Retiro, -1000m));
    }

    [Fact]
    public void FechaFutura_DevuelveError()
    {
        Assert.NotNull(Validar(TipoMovimientoCaja.Aporte, 1000m, fecha: new DateOnly(2026, 12, 25)));
    }

    [Fact]
    public void FechaAnteriorALaApertura_DevuelveError()
    {
        Assert.NotNull(Validar(TipoMovimientoCaja.Aporte, 1000m, fecha: new DateOnly(2026, 12, 19)));
    }

    [Fact]
    public void FechaIgualALaApertura_EsValida()
    {
        Assert.Null(Validar(TipoMovimientoCaja.Aporte, 1000m, fecha: Apertura));
    }

    [Fact]
    public void CuentaInexistente_DevuelveError()
    {
        Assert.NotNull(Validar(TipoMovimientoCaja.Aporte, 1000m, cuentaId: 99));
    }

    [Fact]
    public void CuentaDesactivada_DevuelveError()
    {
        Assert.NotNull(Validar(TipoMovimientoCaja.Aporte, 1000m, cuentaId: 3));
    }

    [Fact]
    public void AjusteSinMotivo_DevuelveError()
    {
        Assert.NotNull(Validar(TipoMovimientoCaja.Ajuste, 5000m));
    }

    [Fact]
    public void AjusteConMotivoEnBlanco_DevuelveError()
    {
        Assert.NotNull(Validar(TipoMovimientoCaja.Ajuste, 5000m, motivo: "   "));
    }

    [Fact]
    public void RetiroMayorAlSaldo_DevuelveError()
    {
        Assert.NotNull(Validar(TipoMovimientoCaja.Retiro, 1000m, saldo: 999m));
    }

    [Fact]
    public void RetiroIgualAlSaldo_EsValido()
    {
        // La cuenta queda en cero, no en negativo
        Assert.Null(Validar(TipoMovimientoCaja.Retiro, 1000m, saldo: 1000m));
    }

    [Fact]
    public void AjusteNegativoMayorAlSaldo_DevuelveError()
    {
        Assert.NotNull(Validar(TipoMovimientoCaja.Ajuste, -2000m, motivo: "Descuadre", saldo: 1000m));
    }

    [Fact]
    public void AporteEnCuentaSinSaldo_EsValido()
    {
        Assert.Null(Validar(TipoMovimientoCaja.Aporte, 1000m, saldo: 0m));
    }

    [Fact]
    public void MontoConSigno_Retiro_EsNegativo()
    {
        Assert.Equal(-5000m, ReglasDeMovimientoManual.MontoConSigno(TipoMovimientoCaja.Retiro, 5000m));
    }

    [Fact]
    public void MontoConSigno_Aporte_EsPositivo()
    {
        Assert.Equal(5000m, ReglasDeMovimientoManual.MontoConSigno(TipoMovimientoCaja.Aporte, 5000m));
    }

    [Fact]
    public void MontoConSigno_Ajuste_ConservaSuSigno()
    {
        Assert.Equal(-5000m, ReglasDeMovimientoManual.MontoConSigno(TipoMovimientoCaja.Ajuste, -5000m));
    }
}