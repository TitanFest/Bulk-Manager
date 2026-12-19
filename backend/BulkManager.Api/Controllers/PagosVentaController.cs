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

public record CrearPagoRequest(DateOnly Fecha, decimal Monto, string? Metodo, string? Notas, int? CuentaId = null);

[ApiController]
[Authorize(Policy = "AccesoNegocio")]
[Route("api/negocios/{negocioId:int}/ventas/{ventaId:int}/pagos")]
public class PagosVentaController(AppDbContext db) : ControllerBase
{
    [HttpGet]
    public async Task<IActionResult> Listar(int negocioId, int ventaId)
    {
        var venta = await db.Ventas
            .AsNoTracking()
            .FirstOrDefaultAsync(v => v.Id == ventaId && v.NegocioId == negocioId);
        if (venta is null)
            return NotFound("La venta no existe en este negocio.");

        var total = await TotalVentaAsync(negocioId, ventaId);

        var pagos = await db.PagosVenta
            .Where(p => p.NegocioId == negocioId && p.VentaId == ventaId)
            .OrderBy(p => p.Fecha).ThenBy(p => p.Id)
            .Select(p => new
            {
                p.Id,
                p.Fecha,
                p.Monto,
                Metodo = p.Metodo.ToString(),
                Cuenta = p.Cuenta != null ? p.Cuenta.Nombre : null,
                p.Notas,
                p.Anulado
            })
            .ToListAsync();

        var pagado = pagos.Where(p => !p.Anulado).Sum(p => p.Monto);

        return Ok(new
        {
            VentaId = ventaId,
            Estado = venta.Estado.ToString(),
            Total = total,
            Pagado = pagado,
            Saldo = total - pagado,
            Pagos = pagos
        });
    }

    [HttpPost]
    public async Task<IActionResult> Crear(int negocioId, int ventaId, CrearPagoRequest request)
    {
        var usuarioId = User.FindFirstValue(ClaimTypes.NameIdentifier);
        if (usuarioId is null) return Unauthorized();

        if (request.Fecha == default)
            return BadRequest("La fecha es obligatoria.");

        if (request.Monto <= 0)
            return BadRequest("El monto debe ser mayor que cero.");

        var metodo = MetodoPago.Efectivo;
        if (!string.IsNullOrWhiteSpace(request.Metodo) &&
            !(Enum.TryParse(request.Metodo.Trim(), ignoreCase: true, out metodo) && Enum.IsDefined(metodo)))
            return BadRequest("El método de pago no es válido (Efectivo, Transferencia u Otro).");

        var venta = await db.Ventas
            .AsNoTracking()
            .FirstOrDefaultAsync(v => v.Id == ventaId && v.NegocioId == negocioId);
        if (venta is null)
            return NotFound("La venta no existe en este negocio.");

        if (venta.Estado != EstadoVenta.Registrada)
            return Conflict("No se pueden registrar pagos en una venta anulada.");

        if (metodo == MetodoPago.Otro && string.IsNullOrWhiteSpace(request.Notas))
            return BadRequest("Un pago \"Otro\" debe llevar notas que describan qué se recibió.");

        var cuentas = await db.Cuentas
            .AsNoTracking()
            .Where(c => c.NegocioId == negocioId)
            .ToListAsync();
        var (cuentaId, errorCuenta) = ResolutorDeCuentas.Resolver(metodo, request.CuentaId, cuentas);
        if (errorCuenta is not null) return BadRequest(errorCuenta);

        // Serializable: dos abonos simultáneos no pueden sumar más que el saldo
        await using var transaccion = await db.Database.BeginTransactionAsync(IsolationLevel.Serializable);

        try
        {
            var total = await TotalVentaAsync(negocioId, ventaId);
            var pagado = await PagadoAsync(negocioId, ventaId);
            var saldo = total - pagado;

            if (request.Monto > saldo)
                return Conflict($"El pago excede el saldo pendiente (saldo: {saldo}).");

            var pago = new PagoVenta
            {
                NegocioId = negocioId,
                VentaId = ventaId,
                Fecha = request.Fecha,
                Monto = request.Monto,
                Metodo = metodo,
                CuentaId = cuentaId,
                Notas = string.IsNullOrWhiteSpace(request.Notas) ? null : request.Notas.Trim(),
                CreadoPorUsuarioId = usuarioId
            };

            db.PagosVenta.Add(pago);
            await db.SaveChangesAsync();
            await transaccion.CommitAsync();

            return CreatedAtAction(nameof(Listar), new { negocioId, ventaId }, new
            {
                pago.Id,
                Total = total,
                Pagado = pagado + pago.Monto,
                Saldo = saldo - pago.Monto
            });
        }
        catch (Exception ex) when (EsConflictoDeConcurrencia(ex))
        {
            return Conflict("Otra operación modificó los pagos al mismo tiempo. Intenta de nuevo.");
        }
    }

    [HttpPost("{pagoId:int}/anular")]
    public async Task<IActionResult> Anular(int negocioId, int ventaId, int pagoId)
    {
        var pago = await db.PagosVenta
            .AsNoTracking()
            .FirstOrDefaultAsync(p => p.Id == pagoId && p.VentaId == ventaId && p.NegocioId == negocioId);
        if (pago is null)
            return NotFound("El pago no existe en esta venta.");

        // Actualización condicional: si dos clics llegan a la vez, solo uno la gana
        var actualizados = await db.PagosVenta
            .Where(p => p.Id == pagoId && p.NegocioId == negocioId && !p.Anulado)
            .ExecuteUpdateAsync(s => s.SetProperty(p => p.Anulado, true));

        if (actualizados == 0)
            return Conflict("El pago ya estaba anulado.");

        var total = await TotalVentaAsync(negocioId, ventaId);
        var pagado = await PagadoAsync(negocioId, ventaId);

        return Ok(new { PagoId = pagoId, Total = total, Pagado = pagado, Saldo = total - pagado });
    }

    // Lo realmente cobrado en la venta: suma de sus líneas (precio final x cantidad - descuento del total)
    private Task<decimal> TotalVentaAsync(int negocioId, int ventaId) =>
        db.DetallesVenta
            .Where(d => d.NegocioId == negocioId && d.VentaId == ventaId)
            .SumAsync(d => d.PrecioFinalUnitario * d.Cantidad - d.DescuentoVentaAsignado);

    // Suma de los pagos que no están anulados
    private Task<decimal> PagadoAsync(int negocioId, int ventaId) =>
        db.PagosVenta
            .Where(p => p.NegocioId == negocioId && p.VentaId == ventaId && !p.Anulado)
            .SumAsync(p => p.Monto);

    // 40001 = fallo de serialización, 40P01 = interbloqueo
    private static bool EsConflictoDeConcurrencia(Exception ex)
    {
        for (var e = ex; e is not null; e = e.InnerException)
            if (e is PostgresException { SqlState: "40001" or "40P01" }) return true;

        return false;
    }
}