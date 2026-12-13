using BulkManager.Api.Data;
using BulkManager.Api.Domain;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace BulkManager.Api.Controllers;

public record CrearVarianteRequest(string Talla, string Color, decimal PrecioVenta, string? Sku);

public record CrearProductoRequest(
    string Nombre,
    string? Descripcion,
    int CategoriaId,
    List<CrearVarianteRequest> Variantes);

[ApiController]
[Authorize(Policy = "AccesoNegocio")]
[Route("api/negocios/{negocioId:int}/productos")]
public class ProductosController(AppDbContext db) : ControllerBase
{
    [HttpGet]
    public async Task<IActionResult> Listar(int negocioId)
    {
        var productos = await db.Productos
            .Where(p => p.NegocioId == negocioId && p.Activo)
            .OrderBy(p => p.Nombre)
            .Select(p => new
            {
                p.Id,
                p.Nombre,
                p.Descripcion,
                Categoria = p.Categoria.Nombre,
                Variantes = p.Variantes
                    .Where(v => v.Activa)
                    .OrderBy(v => v.Color).ThenBy(v => v.Talla)
                    .Select(v => new { v.Id, v.Sku, v.Talla, v.Color, v.PrecioVenta })
            })
            .ToListAsync();

        return Ok(productos);
    }

    [HttpPost]
    public async Task<IActionResult> Crear(int negocioId, CrearProductoRequest request)
    {
        var nombre = request.Nombre?.Trim();
        if (string.IsNullOrWhiteSpace(nombre))
            return BadRequest("El nombre es obligatorio.");

        if (request.Variantes is null || request.Variantes.Count == 0)
            return BadRequest("El producto debe tener al menos una variante.");

        // La categoría debe existir y ser de este negocio
        var categoriaValida = await db.Categorias.AnyAsync(c =>
            c.Id == request.CategoriaId && c.NegocioId == negocioId && c.Activa);
        if (!categoriaValida)
            return BadRequest("La categoría no existe en este negocio.");

        var variantes = new List<VarianteProducto>();
        foreach (var v in request.Variantes)
        {
            var talla = v.Talla?.Trim();
            var color = v.Color?.Trim();
            var sku = string.IsNullOrWhiteSpace(v.Sku) ? null : v.Sku.Trim();

            if (string.IsNullOrWhiteSpace(talla) || string.IsNullOrWhiteSpace(color))
                return BadRequest("Cada variante necesita talla y color.");

            if (v.PrecioVenta <= 0)
                return BadRequest("El precio de venta debe ser mayor que cero.");

            variantes.Add(new VarianteProducto
            {
                NegocioId = negocioId,
                Talla = talla,
                Color = color,
                Sku = sku,
                PrecioVenta = v.PrecioVenta
            });
        }

        // Combinaciones talla + color repetidas dentro de la misma petición
        var hayRepetidas = variantes
            .GroupBy(v => (v.Talla.ToLowerInvariant(), v.Color.ToLowerInvariant()))
            .Any(g => g.Count() > 1);
        if (hayRepetidas)
            return BadRequest("Hay variantes repetidas (misma talla y color).");

        // SKU repetidos dentro de la petición o ya existentes en el negocio
        var skus = variantes.Where(v => v.Sku is not null).Select(v => v.Sku!).ToList();
        if (skus.Count != skus.Distinct().Count())
            return BadRequest("Hay SKU repetidos en la petición.");

        if (skus.Count > 0 && await db.Variantes.AnyAsync(v =>
                v.NegocioId == negocioId && v.Sku != null && skus.Contains(v.Sku)))
            return Conflict("Alguno de los SKU ya existe en este negocio.");

        var producto = new Producto
        {
            NegocioId = negocioId,
            CategoriaId = request.CategoriaId,
            Nombre = nombre,
            Descripcion = string.IsNullOrWhiteSpace(request.Descripcion)
                ? null
                : request.Descripcion.Trim(),
            Variantes = variantes
        };

        // Un solo SaveChanges: producto y variantes se guardan juntos o no se guarda nada
        db.Productos.Add(producto);
        await db.SaveChangesAsync();

        return CreatedAtAction(nameof(Listar), new { negocioId }, new { producto.Id, producto.Nombre });
    }
}