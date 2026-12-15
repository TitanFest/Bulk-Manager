using BulkManager.Api.Data;
using BulkManager.Api.Domain;
using Microsoft.EntityFrameworkCore;

namespace BulkManager.Api.Services;

// Una porción de stock que puede venderse
public class Lote
{
    public int? DetalleCompraId { get; init; }      // lote que viene de una compra
    public long? MovimientoOrigenId { get; init; }  // lote que es el inventario inicial
    public DateTime Orden { get; init; }            // para el orden FIFO
    public decimal? Costo { get; init; }            // costo real por prenda; nulo = desconocido
    public int Quedan { get; set; }
}

// Cuánto sale de cada lote en una venta
public record Porcion(int? DetalleCompraId, long? MovimientoOrigenId, int Cantidad, decimal? Costo);

public static class AsignadorDeLotes
{
    // Calcula los lotes con unidades disponibles de una variante, del más antiguo al más nuevo
    public static async Task<List<Lote>> CargarLotesAsync(AppDbContext db, int negocioId, int varianteId)
    {
        var movimientos = await db.Movimientos
            .Where(m => m.NegocioId == negocioId && m.VarianteProductoId == varianteId)
            .Select(m => new
            {
                m.Id,
                m.Tipo,
                m.Cantidad,
                m.CostoUnitario,
                m.DetalleCompraId,
                m.MovimientoOrigenId
            })
            .ToListAsync();

        var lotes = new List<Lote>();

        // 1) Inventario inicial: el lote más antiguo
        foreach (var inicial in movimientos.Where(m => m.Tipo == TipoMovimiento.InventarioInicial))
        {
            var quedan = inicial.Cantidad +
                         movimientos.Where(m => m.MovimientoOrigenId == inicial.Id).Sum(m => m.Cantidad);

            lotes.Add(new Lote
            {
                MovimientoOrigenId = inicial.Id,
                Orden = DateTime.MinValue,
                Costo = inicial.CostoUnitario,
                Quedan = quedan
            });
        }

        // 2) Lotes de compra: cada línea de compra que ya entró al inventario
        var idsLotes = movimientos
            .Where(m => m.DetalleCompraId != null)
            .Select(m => m.DetalleCompraId!.Value)
            .Distinct()
            .ToList();

        var datosCompra = await db.DetallesCompra
            .Where(d => d.NegocioId == negocioId && idsLotes.Contains(d.Id))
            .Select(d => new
            {
                d.Id,
                d.CostoUnitario,
                d.CompraProveedor.CostoEnvio,
                TotalPrendas = d.CompraProveedor.Detalles.Sum(x => x.Cantidad),
                Fecha = d.CompraProveedor.FechaRecepcion ?? d.CompraProveedor.Fecha
            })
            .ToListAsync();

        foreach (var d in datosCompra)
        {
            var quedan = movimientos.Where(m => m.DetalleCompraId == d.Id).Sum(m => m.Cantidad);
            var envioPorPrenda = d.TotalPrendas > 0 ? Math.Round(d.CostoEnvio / d.TotalPrendas, 2) : 0m;

            lotes.Add(new Lote
            {
                DetalleCompraId = d.Id,
                Orden = d.Fecha.ToDateTime(TimeOnly.MinValue),
                Costo = d.CostoUnitario + envioPorPrenda,   // costo real con domicilio
                Quedan = quedan
            });
        }

        lotes = lotes.OrderBy(l => l.Orden).ThenBy(l => l.DetalleCompraId ?? 0).ToList();

        // 3) Ajustes de stock y salidas sin lote: no pertenecen a ningún lote
        var ajustes = movimientos.Where(m => m.Tipo == TipoMovimiento.Ajuste).Sum(m => m.Cantidad);
        var salidasSinLote = movimientos
            .Where(m => (m.Tipo == TipoMovimiento.SalidaVenta || m.Tipo == TipoMovimiento.AnulacionVenta)
                        && m.DetalleCompraId == null && m.MovimientoOrigenId == null)
            .Sum(m => m.Cantidad);

        var sobrante = ajustes + salidasSinLote;

        if (sobrante < 0)
        {
            // Un ajuste negativo se descuenta de los lotes más antiguos
            var porQuitar = -sobrante;
            foreach (var lote in lotes)
            {
                var quita = Math.Min(lote.Quedan, porQuitar);
                lote.Quedan -= quita;
                porQuitar -= quita;
                if (porQuitar == 0) break;
            }
        }
        else if (sobrante > 0)
        {
            // Un ajuste positivo crea un lote propio, con costo desconocido, que sale al final
            lotes.Add(new Lote { Orden = DateTime.MaxValue, Costo = null, Quedan = sobrante });
        }

        return lotes.Where(l => l.Quedan > 0).ToList();
    }

    // Reparte la cantidad pedida entre los lotes, del más antiguo al más nuevo.
    // Devuelve null si no hay unidades suficientes.
    public static List<Porcion>? Asignar(List<Lote> lotes, int cantidad)
    {
        var porciones = new List<Porcion>();
        var faltan = cantidad;

        foreach (var lote in lotes)
        {
            if (faltan == 0) break;

            var toma = Math.Min(lote.Quedan, faltan);
            if (toma <= 0) continue;

            porciones.Add(new Porcion(lote.DetalleCompraId, lote.MovimientoOrigenId, toma, lote.Costo));
            lote.Quedan -= toma;
            faltan -= toma;
        }

        return faltan == 0 ? porciones : null;
    }
}