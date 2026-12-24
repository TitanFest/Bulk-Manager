using BulkManager.Api.Services;

namespace BulkManager.Tests;

public class FechaColombiaTests
{
    [Fact]
    public void Hoy_A_Las10DeLaNocheEnColombia_SigueSiendoElMismoDia()
    {
        // 10 p. m. del 18 en Colombia son las 03:00 UTC del 19
        var utc = new DateTime(2026, 12, 19, 3, 0, 0, DateTimeKind.Utc);

        Assert.Equal(new DateOnly(2026, 12, 18), FechaColombia.Hoy(utc));
    }

    [Fact]
    public void Hoy_ALaMedianocheEnColombia_CambiaDeDia()
    {
        // 00:00 del 19 en Colombia son las 05:00 UTC
        var utc = new DateTime(2026, 12, 19, 5, 0, 0, DateTimeKind.Utc);

        Assert.Equal(new DateOnly(2026, 12, 19), FechaColombia.Hoy(utc));
    }

    [Fact]
    public void Hoy_DuranteElDia_EsElMismoDiaUtc()
    {
        var utc = new DateTime(2026, 12, 19, 14, 0, 0, DateTimeKind.Utc);

        Assert.Equal(new DateOnly(2026, 12, 19), FechaColombia.Hoy(utc));
    }
}