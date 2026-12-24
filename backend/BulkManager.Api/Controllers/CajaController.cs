using System.Data;
using System.Security.Claims;
using BulkManager.Api.Data;
using BulkManager.Api.Domain;
using BulkManager.Api.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Npgsql;

namespace BulkManager.Api.Controllers;

public record AbrirCajaRequest(DateOnly Fecha, List<SaldoApertura>? Saldos);

public record CrearMovimientoManualRequest(
    string Tipo, int CuentaId, DateOnly Fecha, decimal Monto, string? Motivo);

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

    // NUEVO: los últimos movimientos, del más reciente al más antiguo
    [HttpGet("movimientos")]
    public async Task<IActionResult> Movimientos(int negocioId, int? cuentaId = null)
    {
        var consulta = db.MovimientosCaja
            .AsNoTracking()
            .Where(m => m.NegocioId == negocioId);

        if (cuentaId is not null)
            consulta = consulta.Where(m => m.CuentaId == cuentaId);

        var movimientos = await consulta
            .OrderByDescending(m => m.Fecha).ThenByDescending(m => m.Id)
            .Take(200)
            .Select(m => new
            {
                m.Id,
                m.Fecha,
                m.Tipo,
                Cuenta = m.Cuenta.Nombre,
                m.Monto,
                m.Motivo,
                m.PagoVentaId,
                m.CreadoEn
            })
            .ToListAsync();

        return Ok(movimientos.Select(m => new
        {
            m.Id,
            m.Fecha,
            Tipo = m.Tipo.ToString(),
            m.Cuenta,
            m.Monto,
            m.Motivo,
            m.PagoVentaId,
            m.CreadoEn
        }));
    }

    // NUEVO: aportes, retiros y ajustes
    [HttpPost("movimientos")]
    public async Task<IActionResult> CrearMovimiento(int negocioId, CrearMovimientoManualRequest request)
    {
        var usuarioId = User.FindFirstValue(ClaimTypes.NameIdentifier);
        if (usuarioId is null) return Unauthorized();

        if (!Enum.TryParse<TipoMovimientoCaja>(request.Tipo?.Trim(), ignoreCase: true, out var tipo)
            || !Enum.IsDefined(tipo))
            return BadRequest("El tipo de movimiento no es válido (Aporte, Retiro o Ajuste).");

        var motivo = string.IsNullOrWhiteSpace(request.Motivo) ? null : request.Motivo.Trim();
        if (motivo is { Length: > 300 })
            return BadRequest("El motivo no puede pasar de 300 caracteres.");

        var fechaApertura = await db.Negocios
            .AsNoTracking()
            .Where(n => n.Id == negocioId)
            .Select(n => n.FechaAperturaCaja)
            .FirstOrDefaultAsync();

        var cuentas = await db.Cuentas
            .AsNoTracking()
            .Where(c => c.NegocioId == negocioId)
            .ToListAsync();

        // Serializable: si dos retiros llegan a la vez, no pueden gastar el mismo dinero dos veces
        await using var transaccion = await db.Database.BeginTransactionAsync(IsolationLevel.Serializable);

        try
        {
            var saldo = await db.MovimientosCaja
                .Where(m => m.NegocioId == negocioId && m.CuentaId == request.CuentaId)
                .SumAsync(m => m.Monto);

            var movimientoManual = new MovimientoManual(tipo, request.CuentaId, request.Fecha, request.Monto, motivo);
            var error = ReglasDeMovimientoManual.Validar(
                movimientoManual, FechaColombia.Hoy(), fechaApertura, saldo, cuentas);
            if (error is not null) return BadRequest(error);

            var montoFirmado = ReglasDeMovimientoManual.MontoConSigno(tipo, request.Monto);

            var movimiento = new MovimientoCaja
            {
                NegocioId = negocioId,
                CuentaId = request.CuentaId,
                Fecha = request.Fecha,
                Tipo = tipo,
                Monto = montoFirmado,
                Motivo = motivo,
                CreadoPorUsuarioId = usuarioId
            };
            db.MovimientosCaja.Add(movimiento);

            await db.SaveChangesAsync();
            await transaccion.CommitAsync();

            return CreatedAtAction(nameof(Movimientos), new { negocioId }, new
            {
                movimiento.Id,
                Tipo = tipo.ToString(),
                movimiento.Monto,
                SaldoCuenta = saldo + montoFirmado
            });
        }
        catch (Exception ex) when (EsConflictoDeConcurrencia(ex))
        {
            return Conflict("Otra operación modificó la caja al mismo tiempo. Intenta de nuevo.");
        }
    }

    // Error de PostgreSQL por transacciones simultáneas (serialización o interbloqueo)
    private static bool EsConflictoDeConcurrencia(Exception ex)
    {
        for (var e = ex; e is not null; e = e.InnerException)
            if (e is PostgresException { SqlState: "40001" or "40P01" })
                return true;
        return false;
    }
}