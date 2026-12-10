using BulkManager.Api.Data;
using BulkManager.Api.Domain;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace BulkManager.Api.Controllers;

public record CrearCategoriaRequest(string Nombre);

[ApiController]
[Authorize(Policy = "AccesoNegocio")]
[Route("api/negocios/{negocioId:int}/categorias")]
public class CategoriasController(AppDbContext db) : ControllerBase
{
    [HttpGet]
    public async Task<IActionResult> Listar(int negocioId)
    {
        var categorias = await db.Categorias
            .Where(c => c.NegocioId == negocioId && c.Activa)
            .OrderBy(c => c.Nombre)
            .Select(c => new { c.Id, c.Nombre })
            .ToListAsync();

        return Ok(categorias);
    }

    [HttpPost]
    public async Task<IActionResult> Crear(int negocioId, CrearCategoriaRequest request)
    {
        var nombre = request.Nombre?.Trim();
        if (string.IsNullOrWhiteSpace(nombre))
            return BadRequest("El nombre es obligatorio.");

        if (!await db.Negocios.AnyAsync(n => n.Id == negocioId && n.Activo))
            return NotFound("El negocio no existe.");

        if (await db.Categorias.AnyAsync(c => c.NegocioId == negocioId && c.Nombre == nombre))
            return Conflict("Ya existe una categoría con ese nombre en este negocio.");

        var categoria = new Categoria { NegocioId = negocioId, Nombre = nombre };
        db.Categorias.Add(categoria);
        await db.SaveChangesAsync();

        return CreatedAtAction(nameof(Listar), new { negocioId }, new { categoria.Id, categoria.Nombre });
    }
}