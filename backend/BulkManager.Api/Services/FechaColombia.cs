namespace BulkManager.Api.Services;

public static class FechaColombia
{
    // Colombia es UTC-5 todo el año (no tiene cambio de horario).
    // Sin esto, a partir de las 7 p. m. el servidor creería que ya es mañana.
    public static DateOnly Hoy(DateTime utcAhora) =>
        DateOnly.FromDateTime(utcAhora.AddHours(-5));

    public static DateOnly Hoy() => Hoy(DateTime.UtcNow);
}