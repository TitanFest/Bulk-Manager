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

public record CrearDetalleVentaRequest(
    int VarianteProductoId,
    int Cantidad,
    string? TipoDescuento,
    decimal ValorDescuento,
    string? MotivoDescuento);

public record CrearPagoInicialRequest(
    decimal Monto,
    string? Metodo,
    string? Notas,
    int? CuentaId = null);

public record CrearVentaRequest(
    int? ClienteId,
    DateOnly Fecha,
    string? Notas,
    string? TipoDescuento,
    decimal ValorDescuento,
    string? MotivoDescuento,
    List<CrearDetalleVentaRequest> Detalles,
    List<CrearPagoInicialRequest>? Pagos = null);

[ApiController]
[Authorize(Policy = "AccesoNegocio")]
[Route("api/negocios/{negocioId:int}/ventas")]
public class VentasController(AppDbContext db) : ControllerBase
{
    [HttpGet]
    public async Task<IActionResult> Listar(int negocioId)
    {
        var ventas = await db.Ventas
            .Where(v => v.NegocioId == negocioId)
            .OrderByDescending(v => v.Fecha).ThenByDescending(v => v.Id)
            .Select(v => new
            {
                v.Id,
                v.Fecha,
                Cliente = v.Cliente != null ? v.Cliente.Nombre : null,
                v.Estado,
                v.Notas,
                v.TipoDescuento,
                v.ValorDescuento,
                Detalles = v.Detalles.Select(d => new
                {
                    d.Id,
                    Producto = d.VarianteProducto.Producto.Nombre,
                    d.VarianteProducto.Talla,
                    d.VarianteProducto.Color,
                    d.Cantidad,
                    d.PrecioLista,
                    d.TipoDescuento,
                    d.ValorDescuento,
                    d.PrecioFinalUnitario,
                    d.DescuentoVentaAsignado
                }).ToList()
            })
            .ToListAsync();

        // Costo real de cada línea: suma de sus movimientos de salida
        var idsLineas = ventas.SelectMany(v => v.Detalles).Select(d => d.Id).ToList();
        var salidas = await db.Movimientos
            .Where(m => m.NegocioId == negocioId
                        && m.Tipo == TipoMovimiento.SalidaVenta
                        && m.DetalleVentaId != null
                        && idsLineas.Contains(m.DetalleVentaId.Value))
            .Select(m => new { DetalleVentaId = m.DetalleVentaId!.Value, m.Cantidad, m.CostoUnitario })
            .ToListAsync();

        var resultado = ventas.Select(v =>
        {
            var lineas = v.Detalles.Select(d =>
            {
                var salidasLinea = salidas.Where(s => s.DetalleVentaId == d.Id).ToList();
                decimal? costo = salidasLinea.Any(s => s.CostoUnitario is null)
                    ? null
                    : salidasLinea.Sum(s => -s.Cantidad * s.CostoUnitario!.Value);
                var cobrado = d.PrecioFinalUnitario * d.Cantidad - d.DescuentoVentaAsignado;

                return new
                {
                    d.Id,
                    d.Producto,
                    d.Talla,
                    d.Color,
                    d.Cantidad,
                    d.PrecioLista,
                    TipoDescuento = d.TipoDescuento.ToString(),
                    d.ValorDescuento,
                    d.PrecioFinalUnitario,
                    d.DescuentoVentaAsignado,
                    TotalCobrado = cobrado,
                    Costo = costo,
                    Ganancia = costo is null ? (decimal?)null : cobrado - costo.Value
                };
            }).ToList();

            return new
            {
                v.Id,
                v.Fecha,
                v.Cliente,
                Estado = v.Estado.ToString(),
                v.Notas,
                TipoDescuento = v.TipoDescuento.ToString(),
                v.ValorDescuento,
                Total = lineas.Sum(l => l.TotalCobrado),
                GananciaConocida = lineas.Where(l => l.Ganancia != null).Sum(l => l.Ganancia!.Value),
                HayCostosDesconocidos = lineas.Any(l => l.Ganancia == null),
                Detalles = lineas
            };
        });

        return Ok(resultado);
    }

    [HttpPost]
    public async Task<IActionResult> Crear(int negocioId, CrearVentaRequest request)
    {
        var usuarioId = User.FindFirstValue(ClaimTypes.NameIdentifier);
        if (usuarioId is null) return Unauthorized();

        if (request.Fecha == default)
            return BadRequest("La fecha es obligatoria.");

        if (request.Detalles is null || request.Detalles.Count == 0)
            return BadRequest("La venta debe tener al menos una línea.");

        if (request.Detalles.Any(d => d.Cantidad <= 0))
            return BadRequest("Las cantidades deben ser mayores que cero.");

        if (!TryParseDescuento(request.TipoDescuento, out var tipoVenta))
            return BadRequest("El tipo de descuento de la venta no es válido (Ninguno, Valor o Porcentaje).");

        // El cliente, si se indica, debe existir y ser de este negocio
        if (request.ClienteId is not null)
        {
            var clienteValido = await db.Clientes.AnyAsync(c =>
                c.Id == request.ClienteId && c.NegocioId == negocioId && c.Activo);
            if (!clienteValido)
                return BadRequest("El cliente no existe en este negocio.");
        }

        // Todas las variantes deben existir y ser de este negocio
        var idsVariantes = request.Detalles.Select(d => d.VarianteProductoId).Distinct().ToList();
        var variantes = await db.Variantes
            .Where(v => v.NegocioId == negocioId && v.Activa && idsVariantes.Contains(v.Id))
            .Select(v => new
            {
                v.Id,
                v.PrecioVenta,
                Nombre = v.Producto.Nombre + " " + v.Color + " " + v.Talla
            })
            .ToDictionaryAsync(v => v.Id);

        if (variantes.Count != idsVariantes.Count)
            return BadRequest("Alguna variante no existe en este negocio.");

        // Líneas: precio de lista, descuento de la línea y precio final de cada prenda
        var lineas = new List<DetalleVenta>();
        foreach (var d in request.Detalles)
        {
            if (!TryParseDescuento(d.TipoDescuento, out var tipoLinea))
                return BadRequest("El tipo de descuento de una línea no es válido (Ninguno, Valor o Porcentaje).");

            var lista = variantes[d.VarianteProductoId].PrecioVenta;
            var valorLinea = tipoLinea == TipoDescuento.Ninguno ? 0m : d.ValorDescuento;

            var (precio, error) = CalculadorDeDescuentos.PrecioConDescuento(lista, tipoLinea, valorLinea);
            if (error is not null) return BadRequest(error);

            lineas.Add(new DetalleVenta
            {
                NegocioId = negocioId,
                VarianteProductoId = d.VarianteProductoId,
                Cantidad = d.Cantidad,
                PrecioLista = lista,
                TipoDescuento = tipoLinea,
                ValorDescuento = valorLinea,
                MotivoDescuento = tipoLinea == TipoDescuento.Ninguno ? null : Limpiar(d.MotivoDescuento),
                PrecioFinalUnitario = precio!.Value
            });
        }

        // Descuento sobre el total de la venta ("te dejo todo en tanto")
        var subtotal = lineas.Sum(l => l.PrecioFinalUnitario * l.Cantidad);
        var valorVenta = tipoVenta == TipoDescuento.Ninguno ? 0m : request.ValorDescuento;

        var (descuentoCalculado, errorDescuento) =
            CalculadorDeDescuentos.DescuentoTotal(subtotal, tipoVenta, valorVenta);
        if (errorDescuento is not null) return BadRequest(errorDescuento);
        var descuentoTotal = descuentoCalculado!.Value;

        // Se reparte entre las líneas en proporción a lo que vale cada una
        var repartos = CalculadorDeDescuentos.Repartir(
            lineas.Select(l => l.PrecioFinalUnitario * l.Cantidad).ToList(), descuentoTotal);

        for (var i = 0; i < lineas.Count; i++)
            lineas[i].DescuentoVentaAsignado = repartos[i];

        // Pagos recibidos al momento de la venta
        var cuentas = await db.Cuentas
            .AsNoTracking()
            .Where(c => c.NegocioId == negocioId)
            .ToListAsync();

        var pagosIniciales = new List<PagoVenta>();
        foreach (var p in request.Pagos ?? new List<CrearPagoInicialRequest>())
        {
            var metodo = MetodoPago.Efectivo;
            if (!string.IsNullOrWhiteSpace(p.Metodo) &&
                !(Enum.TryParse(p.Metodo.Trim(), ignoreCase: true, out metodo) && Enum.IsDefined(metodo)))
                return BadRequest("El método de pago no es válido (Efectivo, Transferencia u Otro).");

            if (metodo == MetodoPago.Otro && string.IsNullOrWhiteSpace(p.Notas))
                return BadRequest("Un pago \"Otro\" debe llevar notas que describan qué se recibió.");

            var (cuentaId, errorCuenta) = ResolutorDeCuentas.Resolver(metodo, p.CuentaId, cuentas);
            if (errorCuenta is not null) return BadRequest(errorCuenta);

            pagosIniciales.Add(new PagoVenta
            {
                NegocioId = negocioId,
                Fecha = request.Fecha,
                Monto = p.Monto,
                Metodo = metodo,
                CuentaId = cuentaId,
                Notas = Limpiar(p.Notas),
                CreadoPorUsuarioId = usuarioId
            });
        }

        var errorPagos = ReglasDePago.Validar(
            subtotal - descuentoTotal,
            pagosIniciales.Select(p => p.Monto).ToList(),
            request.ClienteId is not null);
        if (errorPagos is not null) return BadRequest(errorPagos);

        // Serializable: si dos ventas llegan a la vez, no pueden vender la misma prenda dos veces
        await using var transaccion = await db.Database.BeginTransactionAsync(IsolationLevel.Serializable);

        try
        {
            var lotesPorVariante = new Dictionary<int, List<Lote>>();
            var salidas = new List<(DetalleVenta Linea, List<Porcion> Porciones)>();

            foreach (var linea in lineas)
            {
                if (!lotesPorVariante.TryGetValue(linea.VarianteProductoId, out var lotes))
                {
                    lotes = await AsignadorDeLotes.CargarLotesAsync(db, negocioId, linea.VarianteProductoId);
                    lotesPorVariante[linea.VarianteProductoId] = lotes;
                }

                var porciones = AsignadorDeLotes.Asignar(lotes, linea.Cantidad);
                if (porciones is null)
                    return Conflict($"No hay stock suficiente de {variantes[linea.VarianteProductoId].Nombre}.");

                salidas.Add((linea, porciones));
            }

            var venta = new Venta
            {
                NegocioId = negocioId,
                ClienteId = request.ClienteId,
                Fecha = request.Fecha,
                Notas = Limpiar(request.Notas),
                TipoDescuento = tipoVenta,
                ValorDescuento = valorVenta,
                MotivoDescuento = tipoVenta == TipoDescuento.Ninguno ? null : Limpiar(request.MotivoDescuento),
                Estado = EstadoVenta.Registrada,
                CreadoPorUsuarioId = usuarioId,
                Detalles = lineas
            };

            db.Ventas.Add(venta);
            await db.SaveChangesAsync();   // genera los Id de las líneas

            // Una salida por cada lote de donde salieron las prendas, con su costo real
            foreach (var (linea, porciones) in salidas)
            {
                foreach (var p in porciones)
                {
                    db.Movimientos.Add(new MovimientoInventario
                    {
                        NegocioId = negocioId,
                        VarianteProductoId = linea.VarianteProductoId,
                        DetalleVentaId = linea.Id,
                        DetalleCompraId = p.DetalleCompraId,
                        MovimientoOrigenId = p.MovimientoOrigenId,
                        Tipo = TipoMovimiento.SalidaVenta,
                        Cantidad = -p.Cantidad,
                        CostoUnitario = p.Costo,
                        CreadoPorUsuarioId = usuarioId
                    });
                }
            }

            // Los pagos se guardan en la misma transacción que la venta y el stock
            foreach (var pago in pagosIniciales)
            {
                pago.VentaId = venta.Id;
                db.PagosVenta.Add(pago);
            }

            await db.SaveChangesAsync();
            await transaccion.CommitAsync();

            // Respuesta con la ganancia de cada línea y de la venta
            var detallesRespuesta = salidas.Select(s =>
            {
                var cobrado = s.Linea.PrecioFinalUnitario * s.Linea.Cantidad - s.Linea.DescuentoVentaAsignado;
                decimal? costo = s.Porciones.Any(p => p.Costo is null)
                    ? null
                    : s.Porciones.Sum(p => p.Cantidad * p.Costo!.Value);

                return new
                {
                    s.Linea.Id,
                    Variante = variantes[s.Linea.VarianteProductoId].Nombre,
                    s.Linea.Cantidad,
                    s.Linea.PrecioLista,
                    s.Linea.PrecioFinalUnitario,
                    s.Linea.DescuentoVentaAsignado,
                    TotalCobrado = cobrado,
                    Costo = costo,
                    Ganancia = costo is null ? (decimal?)null : cobrado - costo.Value
                };
            }).ToList();

            var resultado = new
            {
                venta.Id,
                Subtotal = subtotal,
                DescuentoTotal = descuentoTotal,
                Total = subtotal - descuentoTotal,
                Pagado = pagosIniciales.Sum(p => p.Monto),
                Saldo = subtotal - descuentoTotal - pagosIniciales.Sum(p => p.Monto),
                GananciaConocida = detallesRespuesta.Where(d => d.Ganancia != null).Sum(d => d.Ganancia!.Value),
                HayCostosDesconocidos = detallesRespuesta.Any(d => d.Ganancia == null),
                Detalles = detallesRespuesta
            };

            return CreatedAtAction(nameof(Listar), new { negocioId }, resultado);
        }
        catch (Exception ex) when (EsConflictoDeConcurrencia(ex))
        {
            return Conflict("Otra operación modificó el inventario al mismo tiempo. Intenta de nuevo.");
        }
    }

    // "Ninguno", "Valor" o "Porcentaje"; vacío equivale a "Ninguno"
    private static bool TryParseDescuento(string? texto, out TipoDescuento tipo)
    {
        if (string.IsNullOrWhiteSpace(texto))
        {
            tipo = TipoDescuento.Ninguno;
            return true;
        }

        return Enum.TryParse(texto.Trim(), ignoreCase: true, out tipo) && Enum.IsDefined(tipo);
    }

    private static string? Limpiar(string? texto) =>
        string.IsNullOrWhiteSpace(texto) ? null : texto.Trim();

    // 40001 = fallo de serialización, 40P01 = interbloqueo
    private static bool EsConflictoDeConcurrencia(Exception ex)
    {
        for (var e = ex; e is not null; e = e.InnerException)
            if (e is PostgresException { SqlState: "40001" or "40P01" }) return true;

        return false;
    }
}