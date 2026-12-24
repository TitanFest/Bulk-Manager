using System.Security.Claims;
using BulkManager.Api.Data;
using BulkManager.Api.Domain;
using BulkManager.Api.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace BulkManager.Api.Controllers;

public record AbrirCajaRequest(DateOnly Fecha, List<SaldoApertura>? Saldos);

[ApiController]
[Authorize(Policy = "AccesoNegocio")]
[Route("api/negocios/{negocioId:int}/caja")]
public class CajaController(AppDbContext db) : ControllerBase
{
    // Cuánto dinero hay en cada cuenta y en total
    [HttpGet("saldos")]
    public async Task<IActionResult> Saldos(int negocioId)
    {
        var fechaApertura = await db.Negocios
            .Where(n => n.Id == negocioId)
            .Select(n => n.FechaAperturaCaja)
            .FirstOrDefaultAsync();

        var cuentas = await db.Cuentas
            .AsNoTracking()
            .Where(c => c.NegocioId == negocioId)
            .Select(c => new
            {
                c.Id,
                c.Nombre,
                c.Tipo,
                c.Activa,
                Saldo = db.MovimientosCaja
                    .Where(m => m.CuentaId == c.Id)
                    .Sum(m => m.Monto)
            })
            .ToListAsync();

        var respuesta = cuentas
            .OrderBy(c => c.Tipo).ThenBy(c => c.Nombre)
            .Select(c => new { c.Id, c.Nombre, Tipo = c.Tipo.ToString(), c.Activa, c.Saldo })
            .ToList();

        return Ok(new
        {
            FechaApertura = fechaApertura,
            Total = respuesta.Sum(c => c.Saldo),
            Cuentas = respuesta
        });
    }

    // Los dueños declaran cuánto tienen en cada cuenta. Se hace una sola vez.
    [HttpPost("apertura")]
    public async Task<IActionResult> Abrir(int negocioId, AbrirCajaRequest request)
    {
        var usuarioId = User.FindFirstValue(ClaimTypes.NameIdentifier);
        if (usuarioId is null) return Unauthorized();

        var negocio = await db.Negocios
            .AsNoTracking()
            .FirstOrDefaultAsync(n => n.Id == negocioId);
        if (negocio is null) return NotFound("El negocio no existe.");

        var cuentas = await db.Cuentas
            .AsNoTracking()
            .Where(c => c.NegocioId == negocioId)
            .ToListAsync();

        var saldos = request.Saldos ?? new List<SaldoApertura>();

        var error = ReglasDeApertura.Validar(
            request.Fecha, FechaColombia.Hoy(), negocio.FechaAperturaCaja is not null, saldos, cuentas);
        if (error is not null) return BadRequest(error);

        await using var transaccion = await db.Database.BeginTransactionAsync();

        // Se "reclama" la apertura de forma atómica: si dos peticiones llegan a la vez,
        // solo una encuentra la fecha vacía y la otra recibe 0 filas modificadas.
        var reclamada = await db.Negocios
            .Where(n => n.Id == negocioId && n.FechaAperturaCaja == null)
            .ExecuteUpdateAsync(s => s.SetProperty(n => n.FechaAperturaCaja, request.Fecha));
        if (reclamada == 0)
            return Conflict("La caja de este negocio ya fue abierta.");

        // Un movimiento de saldo inicial por cada cuenta que tenga dinero
        foreach (var saldo in saldos.Where(s => s.Monto > 0))
        {
            db.MovimientosCaja.Add(new MovimientoCaja
            {
                NegocioId = negocioId,
                CuentaId = saldo.CuentaId,
                Fecha = request.Fecha,
                Tipo = TipoMovimientoCaja.SaldoInicial,
                Monto = saldo.Monto,
                CreadoPorUsuarioId = usuarioId
            });
        }

        await db.SaveChangesAsync();
        await transaccion.CommitAsync();

        return Ok(new
        {
            FechaApertura = request.Fecha,
            Saldos = saldos.Where(s => s.Monto > 0)
        });
    }
}