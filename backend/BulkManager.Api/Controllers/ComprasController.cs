using System.Security.Claims;
using BulkManager.Api.Data;
using BulkManager.Api.Domain;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace BulkManager.Api.Controllers;

public record CrearDetalleCompraRequest(int VarianteProductoId, int Cantidad, decimal CostoUnitario);

public record CrearCompraRequest(
    int ProveedorId,
    DateOnly Fecha,
    decimal? CostoEnvio,
    string? Notas,
    List<CrearDetalleCompraRequest> Detalles);

// CostoEnvio es opcional: si se envía, reemplaza el que tenía la compra
public record RecibirCompraRequest(DateOnly FechaRecepcion, decimal? CostoEnvio);

[ApiController]
[Authorize(Policy = "AccesoNegocio")]
[Route("api/negocios/{negocioId:int}/compras")]
public class ComprasController(AppDbContext db) : ControllerBase
{
    [HttpGet]
    public async Task<IActionResult> Listar(int negocioId)
    {
        var compras = await db.Compras
            .Where(c => c.NegocioId == negocioId)
            .OrderByDescending(c => c.Fecha).ThenByDescending(c => c.Id)
            .Select(c => new
            {
                c.Id,
                c.Fecha,
                c.FechaRecepcion,
                Proveedor = c.Proveedor.Nombre,
                Estado = c.Estado.ToString(),
                c.Notas,
                c.CostoEnvio,
                Detalles = c.Detalles.Select(d => new
                {
                    d.Id,
                    Producto = d.VarianteProducto.Producto.Nombre,
                    d.VarianteProducto.Talla,
                    d.VarianteProducto.Color,
                    d.Cantidad,
                    d.CostoUnitario
                }).ToList()
            })
            .ToListAsync();

        // Los cálculos con el domicilio se hacen en memoria
        var resultado = compras.Select(c =>
        {
            var totalPrendas = c.Detalles.Sum(d => d.Cantidad);
            var envioPorPrenda = totalPrendas > 0 ? Math.Round(c.CostoEnvio / totalPrendas, 2) : 0m;

            return new
            {
                c.Id,
                c.Fecha,
                c.FechaRecepcion,
                c.Proveedor,
                c.Estado,
                c.Notas,
                c.CostoEnvio,
                EnvioPorPrenda = envioPorPrenda,
                TotalProductos = c.Detalles.Sum(d => d.Cantidad * d.CostoUnitario),
                TotalConEnvio = c.Detalles.Sum(d => d.Cantidad * d.CostoUnitario) + c.CostoEnvio,
                Detalles = c.Detalles.Select(d => new
                {
                    d.Id,
                    d.Producto,
                    d.Talla,
                    d.Color,
                    d.Cantidad,
                    d.CostoUnitario,
                    CostoRealUnitario = d.CostoUnitario + envioPorPrenda
                })
            };
        });

        return Ok(resultado);
    }

    [HttpPost]
    public async Task<IActionResult> Crear(int negocioId, CrearCompraRequest request)
    {
        if (request.Fecha == default)
            return BadRequest("La fecha es obligatoria.");

        if (request.Detalles is null || request.Detalles.Count == 0)
            return BadRequest("La compra debe tener al menos una línea.");

        if (request.Detalles.Any(d => d.Cantidad <= 0))
            return BadRequest("Las cantidades deben ser mayores que cero.");

        if (request.Detalles.Any(d => d.CostoUnitario < 0))
            return BadRequest("El costo unitario no puede ser negativo.");

        if (request.CostoEnvio is < 0)
            return BadRequest("El costo del domicilio no puede ser negativo.");

        // El proveedor debe existir y ser de este negocio
        var proveedorValido = await db.Proveedores.AnyAsync(p =>
            p.Id == request.ProveedorId && p.NegocioId == negocioId && p.Activo);
        if (!proveedorValido)
            return BadRequest("El proveedor no existe en este negocio.");

        // Todas las variantes deben existir y ser de este negocio
        var idsVariantes = request.Detalles.Select(d => d.VarianteProductoId).Distinct().ToList();
        var variantesValidas = await db.Variantes.CountAsync(v =>
            v.NegocioId == negocioId && v.Activa && idsVariantes.Contains(v.Id));
        if (variantesValidas != idsVariantes.Count)
            return BadRequest("Alguna variante no existe en este negocio.");

        var usuarioId = User.FindFirstValue(ClaimTypes.NameIdentifier);
        if (usuarioId is null) return Unauthorized();

        // Nace como "Pedida": todavía no suma al inventario
        var compra = new CompraProveedor
        {
            NegocioId = negocioId,
            ProveedorId = request.ProveedorId,
            Fecha = request.Fecha,
            CostoEnvio = request.CostoEnvio ?? 0m,
            Notas = string.IsNullOrWhiteSpace(request.Notas) ? null : request.Notas.Trim(),
            Estado = EstadoCompra.Pedida,
            CreadoPorUsuarioId = usuarioId,
            Detalles = request.Detalles.Select(d => new DetalleCompra
            {
                NegocioId = negocioId,
                VarianteProductoId = d.VarianteProductoId,
                Cantidad = d.Cantidad,
                CostoUnitario = d.CostoUnitario
            }).ToList()
        };

        // Un solo SaveChanges: la compra y todas sus líneas se guardan juntas o no se guarda nada
        db.Compras.Add(compra);
        await db.SaveChangesAsync();

        return CreatedAtAction(nameof(Listar), new { negocioId }, new { compra.Id });
    }

    [HttpPost("{compraId:int}/recibir")]
    public async Task<IActionResult> Recibir(int negocioId, int compraId, RecibirCompraRequest request)
    {
        var usuarioId = User.FindFirstValue(ClaimTypes.NameIdentifier);
        if (usuarioId is null) return Unauthorized();

        var compra = await db.Compras
            .AsNoTracking()
            .Include(c => c.Detalles)
            .FirstOrDefaultAsync(c => c.Id == compraId && c.NegocioId == negocioId);

        if (compra is null)
            return NotFound("La compra no existe en este negocio.");

        if (compra.Estado != EstadoCompra.Pedida)
            return Conflict($"La compra está en estado {compra.Estado}; solo se puede recibir una compra Pedida.");

        if (request.FechaRecepcion == default || request.FechaRecepcion < compra.Fecha)
            return BadRequest("La fecha de recepción no puede ser anterior a la fecha del pedido.");

        if (request.CostoEnvio is < 0)
            return BadRequest("El costo del domicilio no puede ser negativo.");

        // Si no se indica un domicilio nuevo, se conserva el que tenía la compra
        var costoEnvio = request.CostoEnvio ?? compra.CostoEnvio;

        // Todo o nada: cambio de estado + entradas al inventario en una sola transacción
        await using var transaccion = await db.Database.BeginTransactionAsync();

        // Actualización condicional: si dos clics llegan a la vez, solo uno la gana
        var actualizadas = await db.Compras
            .Where(c => c.Id == compraId && c.NegocioId == negocioId && c.Estado == EstadoCompra.Pedida)
            .ExecuteUpdateAsync(s => s
                .SetProperty(c => c.Estado, EstadoCompra.Recibida)
                .SetProperty(c => c.FechaRecepcion, request.FechaRecepcion)
                .SetProperty(c => c.CostoEnvio, costoEnvio));

        if (actualizadas == 0)
            return Conflict("La compra ya fue procesada.");

        // Cada línea de la compra se convierte en un lote en el inventario
        foreach (var detalle in compra.Detalles)
        {
            db.Movimientos.Add(new MovimientoInventario
            {
                NegocioId = negocioId,
                VarianteProductoId = detalle.VarianteProductoId,
                DetalleCompraId = detalle.Id,
                Tipo = TipoMovimiento.EntradaCompra,
                Cantidad = detalle.Cantidad,
                CreadoPorUsuarioId = usuarioId
            });
        }

        await db.SaveChangesAsync();
        await transaccion.CommitAsync();

        return Ok(new { compra.Id, Estado = EstadoCompra.Recibida.ToString(), CostoEnvio = costoEnvio });
    }
}