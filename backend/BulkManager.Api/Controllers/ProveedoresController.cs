using BulkManager.Api.Data;
using BulkManager.Api.Domain;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace BulkManager.Api.Controllers;

public record CrearProveedorRequest(string Nombre, string? Telefono, string? Notas);

[ApiController]
[Authorize(Policy = "AccesoNegocio")]
[Route("api/negocios/{negocioId:int}/proveedores")]
public class ProveedoresController(AppDbContext db) : ControllerBase
{
    [HttpGet]
    public async Task<IActionResult> Listar(int negocioId)
    {
        var proveedores = await db.Proveedores
            .Where(p => p.NegocioId == negocioId && p.Activo)
            .OrderBy(p => p.Nombre)
            .Select(p => new { p.Id, p.Nombre, p.Telefono, p.Notas })
            .ToListAsync();

        return Ok(proveedores);
    }

    [HttpPost]
    public async Task<IActionResult> Crear(int negocioId, CrearProveedorRequest request)
    {
        var nombre = request.Nombre?.Trim();
        if (string.IsNullOrWhiteSpace(nombre))
            return BadRequest("El nombre es obligatorio.");

        if (await db.Proveedores.AnyAsync(p => p.NegocioId == negocioId && p.Nombre == nombre))
            return Conflict("Ya existe un proveedor con ese nombre en este negocio.");

        var proveedor = new Proveedor
        {
            NegocioId = negocioId,
            Nombre = nombre,
            Telefono = string.IsNullOrWhiteSpace(request.Telefono) ? null : request.Telefono.Trim(),
            Notas = string.IsNullOrWhiteSpace(request.Notas) ? null : request.Notas.Trim()
        };

        db.Proveedores.Add(proveedor);
        await db.SaveChangesAsync();

        return CreatedAtAction(nameof(Listar), new { negocioId }, new { proveedor.Id, proveedor.Nombre });
    }
}