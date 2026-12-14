using BulkManager.Api.Data;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace BulkManager.Api.Controllers;

[ApiController]
[Authorize(Policy = "AccesoNegocio")]
[Route("api/negocios/{negocioId:int}/inventario")]
public class InventarioController(AppDbContext db) : ControllerBase
{
    [HttpGet]
    public async Task<IActionResult> Listar(int negocioId)
    {
        // Stock total por variante: suma de todos sus movimientos
        var stockPorVariante = await db.Movimientos
            .Where(m => m.NegocioId == negocioId)
            .GroupBy(m => m.VarianteProductoId)
            .Select(g => new { VarianteId = g.Key, Stock = g.Sum(m => m.Cantidad) })
            .ToListAsync();

        // Stock por lote (línea de compra): lo que queda de cada compra
        var stockPorLote = await db.Movimientos
            .Where(m => m.NegocioId == negocioId && m.DetalleCompraId != null)
            .GroupBy(m => m.DetalleCompraId!.Value)
            .Select(g => new { DetalleId = g.Key, Quedan = g.Sum(m => m.Cantidad) })
            .ToListAsync();

        var lotes = await db.DetallesCompra
            .Where(d => d.NegocioId == negocioId)
            .Select(d => new
            {
                d.Id,
                d.VarianteProductoId,
                d.CostoUnitario,
                d.Cantidad,
                Proveedor = d.CompraProveedor.Proveedor.Nombre,
                Fecha = d.CompraProveedor.FechaRecepcion ?? d.CompraProveedor.Fecha
            })
            .ToListAsync();

        var variantes = await db.Variantes
            .Where(v => v.NegocioId == negocioId && v.Activa)
            .OrderBy(v => v.Producto.Nombre).ThenBy(v => v.Color).ThenBy(v => v.Talla)
            .Select(v => new
            {
                v.Id,
                Producto = v.Producto.Nombre,
                v.Talla,
                v.Color,
                v.Sku
            })
            .ToListAsync();

        var resultado = variantes.Select(v => new
        {
            v.Id,
            v.Producto,
            v.Talla,
            v.Color,
            v.Sku,
            Stock = stockPorVariante.FirstOrDefault(s => s.VarianteId == v.Id)?.Stock ?? 0,
            Lotes = lotes
                .Where(l => l.VarianteProductoId == v.Id)
                .Select(l => new
                {
                    LoteId = l.Id,
                    l.Proveedor,
                    l.Fecha,
                    l.CostoUnitario,
                    Quedan = stockPorLote.FirstOrDefault(s => s.DetalleId == l.Id)?.Quedan ?? 0
                })
                // Solo lotes que ya entraron al inventario (compras recibidas)
                .Where(l => stockPorLote.Any(s => s.DetalleId == l.LoteId))
                .OrderBy(l => l.Fecha)
                .ToList()
        });

        return Ok(resultado);
    }
}