using BulkManager.Api.Data;
using BulkManager.Api.Domain;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace BulkManager.Api.Controllers;

public record CrearCuentaRequest(string Nombre, string? Tipo);

[ApiController]
[Authorize(Policy = "AccesoNegocio")]
[Route("api/negocios/{negocioId:int}/cuentas")]
public class CuentasController(AppDbContext db) : ControllerBase
{
    [HttpGet]
    public async Task<IActionResult> Listar(int negocioId)
    {
        var cuentas = await db.Cuentas
            .AsNoTracking()
            .Where(c => c.NegocioId == negocioId)
            .ToListAsync();

        // Primero las de efectivo, luego las digitales, cada grupo por nombre
        var respuesta = cuentas
            .OrderBy(c => c.Tipo).ThenBy(c => c.Nombre)
            .Select(c => new { c.Id, c.Nombre, Tipo = c.Tipo.ToString(), c.Activa });

        return Ok(respuesta);
    }

    [HttpPost]
    public async Task<IActionResult> Crear(int negocioId, CrearCuentaRequest request)
    {
        var nombre = request.Nombre?.Trim();
        if (string.IsNullOrWhiteSpace(nombre))
            return BadRequest("El nombre es obligatorio.");
        if (nombre.Length > 50)
            return BadRequest("El nombre no puede pasar de 50 caracteres.");

        var tipo = TipoCuenta.Digital;
        if (!string.IsNullOrWhiteSpace(request.Tipo) &&
            !(Enum.TryParse(request.Tipo.Trim(), ignoreCase: true, out tipo) && Enum.IsDefined(tipo)))
            return BadRequest("El tipo de cuenta no es válido (Efectivo o Digital).");

        var existe = await db.Cuentas.AnyAsync(c =>
            c.NegocioId == negocioId && c.Nombre.ToLower() == nombre.ToLower());
        if (existe)
            return Conflict("Ya existe una cuenta con ese nombre en este negocio.");

        var cuenta = new Cuenta { NegocioId = negocioId, Nombre = nombre, Tipo = tipo };
        db.Cuentas.Add(cuenta);

        try
        {
            await db.SaveChangesAsync();
        }
        catch (DbUpdateException)
        {
            // Dos peticiones simultáneas con el mismo nombre: la base de datos lo impide
            return Conflict("Ya existe una cuenta con ese nombre en este negocio.");
        }

        return CreatedAtAction(nameof(Listar), new { negocioId },
            new { cuenta.Id, cuenta.Nombre, Tipo = cuenta.Tipo.ToString() });
    }

    [HttpPost("{cuentaId:int}/desactivar")]
    public async Task<IActionResult> Desactivar(int negocioId, int cuentaId)
    {
        var cuenta = await db.Cuentas.FirstOrDefaultAsync(c => c.Id == cuentaId && c.NegocioId == negocioId);
        if (cuenta is null)
            return NotFound("La cuenta no existe en este negocio.");
        if (!cuenta.Activa)
            return Conflict("La cuenta ya estaba desactivada.");

        // Los pagos en efectivo necesitan al menos una cuenta de efectivo activa
        if (cuenta.Tipo == TipoCuenta.Efectivo)
        {
            var hayOtra = await db.Cuentas.AnyAsync(c =>
                c.NegocioId == negocioId && c.Tipo == TipoCuenta.Efectivo && c.Activa && c.Id != cuentaId);
            if (!hayOtra)
                return Conflict("No puedes desactivar la única cuenta de efectivo activa.");
        }

        cuenta.Activa = false;
        await db.SaveChangesAsync();

        return Ok(new { cuenta.Id, cuenta.Activa });
    }

    [HttpPost("{cuentaId:int}/activar")]
    public async Task<IActionResult> Activar(int negocioId, int cuentaId)
    {
        var cuenta = await db.Cuentas.FirstOrDefaultAsync(c => c.Id == cuentaId && c.NegocioId == negocioId);
        if (cuenta is null)
            return NotFound("La cuenta no existe en este negocio.");
        if (cuenta.Activa)
            return Conflict("La cuenta ya estaba activa.");

        cuenta.Activa = true;
        await db.SaveChangesAsync();

        return Ok(new { cuenta.Id, cuenta.Activa });
    }
}