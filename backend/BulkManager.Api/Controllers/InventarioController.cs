using System.Data;
using System.Security.Claims;
using BulkManager.Api.Data;
using BulkManager.Api.Domain;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace BulkManager.Api.Controllers;

public record CargaInicialRequest(
    int VarianteProductoId,
    int Cantidad,
    decimal? CostoUnitario,
    int? ProveedorId);

public record AjusteRequest(
    int VarianteProductoId,
    int Cantidad,
    string Motivo,
    bool Confirmar);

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

    [HttpPost("inicial")]
    public async Task<IActionResult> CargarInicial(int negocioId, CargaInicialRequest request)
    {
        var usuarioId = User.FindFirstValue(ClaimTypes.NameIdentifier);
        if (usuarioId is null) return Unauthorized();

        if (request.Cantidad <= 0)
            return BadRequest("La cantidad debe ser mayor que cero.");

        if (request.CostoUnitario is < 0)
            return BadRequest("El costo unitario no puede ser negativo.");

        var varianteValida = await db.Variantes.AnyAsync(v =>
            v.Id == request.VarianteProductoId && v.NegocioId == negocioId && v.Activa);
        if (!varianteValida)
            return BadRequest("La variante no existe en este negocio.");

        if (request.ProveedorId is not null)
        {
            var proveedorValido = await db.Proveedores.AnyAsync(p =>
                p.Id == request.ProveedorId && p.NegocioId == negocioId && p.Activo);
            if (!proveedorValido)
                return BadRequest("El proveedor no existe en este negocio.");
        }

        // El inventario inicial se carga una sola vez por variante;
        // para corregir después se usa un ajuste.
        var yaTiene = await db.Movimientos.AnyAsync(m =>
            m.NegocioId == negocioId &&
            m.VarianteProductoId == request.VarianteProductoId &&
            m.Tipo == TipoMovimiento.InventarioInicial);
        if (yaTiene)
            return Conflict("Esta variante ya tiene inventario inicial. Para corregir el stock usa un ajuste.");

        db.Movimientos.Add(new MovimientoInventario
        {
            NegocioId = negocioId,
            VarianteProductoId = request.VarianteProductoId,
            Tipo = TipoMovimiento.InventarioInicial,
            Cantidad = request.Cantidad,
            CostoUnitario = request.CostoUnitario,   // nulo si no lo saben, nunca 0
            ProveedorId = request.ProveedorId,       // nulo si no lo saben
            CreadoPorUsuarioId = usuarioId
        });

        await db.SaveChangesAsync();

        return Ok(new { request.VarianteProductoId, request.Cantidad });
    }

    [HttpPost("ajustes")]
    public async Task<IActionResult> Ajustar(int negocioId, AjusteRequest request)
    {
        var usuarioId = User.FindFirstValue(ClaimTypes.NameIdentifier);
        if (usuarioId is null) return Unauthorized();

        // Confirmación extra: el servidor la exige aunque el frontend falle
        if (!request.Confirmar)
            return BadRequest("Debes confirmar el ajuste de stock.");

        if (request.Cantidad == 0)
            return BadRequest("La cantidad del ajuste no puede ser cero.");

        var motivo = request.Motivo?.Trim();
        if (string.IsNullOrWhiteSpace(motivo))
            return BadRequest("El motivo del ajuste es obligatorio.");
        if (motivo.Length > 300)
            return BadRequest("El motivo no puede superar 300 caracteres.");

        var varianteValida = await db.Variantes.AnyAsync(v =>
            v.Id == request.VarianteProductoId && v.NegocioId == negocioId && v.Activa);
        if (!varianteValida)
            return BadRequest("La variante no existe en este negocio.");

        // Serializable: si dos ajustes llegan a la vez, no pueden dejar el stock en negativo
        await using var transaccion = await db.Database.BeginTransactionAsync(IsolationLevel.Serializable);

        var stockActual = await db.Movimientos
            .Where(m => m.NegocioId == negocioId && m.VarianteProductoId == request.VarianteProductoId)
            .SumAsync(m => m.Cantidad);

        var stockNuevo = stockActual + request.Cantidad;
        if (stockNuevo < 0)
            return Conflict($"El ajuste dejaría el stock en negativo (stock actual: {stockActual}).");

        db.Movimientos.Add(new MovimientoInventario
        {
            NegocioId = negocioId,
            VarianteProductoId = request.VarianteProductoId,
            Tipo = TipoMovimiento.Ajuste,
            Cantidad = request.Cantidad,
            Motivo = motivo,
            CreadoPorUsuarioId = usuarioId
        });

        await db.SaveChangesAsync();
        await transaccion.CommitAsync();

        return Ok(new { StockAnterior = stockActual, StockNuevo = stockNuevo });
    }
}