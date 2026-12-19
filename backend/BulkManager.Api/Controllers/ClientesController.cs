using System.Text.RegularExpressions;
using BulkManager.Api.Data;
using BulkManager.Api.Domain;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace BulkManager.Api.Controllers;

public record CrearClienteRequest(string Nombre, string? Documento, string? Telefono, string? Notas);

[ApiController]
[Authorize(Policy = "AccesoNegocio")]
[Route("api/negocios/{negocioId:int}/clientes")]
public partial class ClientesController(AppDbContext db) : ControllerBase
{
    // Solo letras, números y guion (cubre cédula, NIT con dígito de verificación, etc.)
    [GeneratedRegex(@"^[A-Za-z0-9\-]{5,20}$")]
    private static partial Regex DocumentoValido();

    [HttpGet]
    public async Task<IActionResult> Listar(int negocioId)
    {
        var clientes = await db.Clientes
            .Where(c => c.NegocioId == negocioId && c.Activo)
            .OrderBy(c => c.Nombre)
            .Select(c => new { c.Id, c.Nombre, c.Documento, c.Telefono, c.Notas })
            .ToListAsync();

        return Ok(clientes);
    }

    // Lo que ha comprado un cliente, cuánto ha pagado y cuánto debe
    [HttpGet("{clienteId:int}/historial")]
    public async Task<IActionResult> Historial(int negocioId, int clienteId)
    {
        var cliente = await db.Clientes
            .AsNoTracking()
            .Where(c => c.Id == clienteId && c.NegocioId == negocioId)
            .Select(c => new { c.Id, c.Nombre, c.Documento, c.Telefono, c.Notas })
            .FirstOrDefaultAsync();
        if (cliente is null)
            return NotFound("El cliente no existe en este negocio.");

        var ventas = await db.Ventas
            .Where(v => v.NegocioId == negocioId && v.ClienteId == clienteId)
            .OrderByDescending(v => v.Fecha).ThenByDescending(v => v.Id)
            .Select(v => new
            {
                v.Id,
                v.Fecha,
                v.Estado,
                TotalLista = v.Detalles.Sum(d => d.PrecioLista * d.Cantidad),
                Total = v.Detalles.Sum(d => d.PrecioFinalUnitario * d.Cantidad - d.DescuentoVentaAsignado),
                DescuentoSobreElTotal = v.Detalles.Sum(d => d.DescuentoVentaAsignado),
                Pagado = db.PagosVenta
                    .Where(p => p.VentaId == v.Id && !p.Anulado)
                    .Sum(p => p.Monto),
                Detalles = v.Detalles
                    .OrderBy(d => d.Id)
                    .Select(d => new
                    {
                        Producto = d.VarianteProducto.Producto.Nombre,
                        d.VarianteProducto.Talla,
                        d.VarianteProducto.Color,
                        d.Cantidad,
                        d.PrecioLista,
                        DescuentoPorPrenda = d.PrecioLista - d.PrecioFinalUnitario,
                        PrecioFinal = d.PrecioFinalUnitario
                    })
                    .ToList()
            })
            .ToListAsync();

        // Las ventas anuladas se muestran, pero no cuentan en el resumen
        var registradas = ventas.Where(v => v.Estado == EstadoVenta.Registrada).ToList();
        var totalComprado = registradas.Sum(v => v.Total);
        var totalPagado = registradas.Sum(v => v.Pagado);

        return Ok(new
        {
            Cliente = cliente,
            Resumen = new
            {
                NumeroVentas = registradas.Count,
                TotalComprado = totalComprado,
                TotalPagado = totalPagado,
                SaldoPendiente = totalComprado - totalPagado
            },
            Ventas = ventas.Select(v => new
            {
                v.Id,
                v.Fecha,
                Estado = v.Estado.ToString(),
                v.TotalLista,
                DescuentoTotal = v.TotalLista - v.Total,
                v.Total,
                v.Pagado,
                Saldo = v.Total - v.Pagado,
                Desglose = new
                {
                    DescuentoEnPrendas = v.TotalLista - v.Total - v.DescuentoSobreElTotal,
                    v.DescuentoSobreElTotal
                },
                v.Detalles
            })
        });
    }

    [HttpPost]
    public async Task<IActionResult> Crear(int negocioId, CrearClienteRequest request)
    {
        var nombre = request.Nombre?.Trim();
        if (string.IsNullOrWhiteSpace(nombre))
            return BadRequest("El nombre es obligatorio.");

        // Documento opcional: quitamos espacios y puntos antes de validarlo
        string? documento = null;
        if (!string.IsNullOrWhiteSpace(request.Documento))
        {
            documento = request.Documento.Replace(" ", "").Replace(".", "");
            if (!DocumentoValido().IsMatch(documento))
                return BadRequest("El documento debe tener entre 5 y 20 caracteres (letras, números o guion).");

            if (await db.Clientes.AnyAsync(c => c.NegocioId == negocioId && c.Documento == documento))
                return Conflict("Ya existe un cliente con ese documento en este negocio.");
        }

        var cliente = new Cliente
        {
            NegocioId = negocioId,
            Nombre = nombre,
            Documento = documento,
            Telefono = string.IsNullOrWhiteSpace(request.Telefono) ? null : request.Telefono.Trim(),
            Notas = string.IsNullOrWhiteSpace(request.Notas) ? null : request.Notas.Trim()
        };

        db.Clientes.Add(cliente);

        try
        {
            await db.SaveChangesAsync();
        }
        catch (DbUpdateException) when (documento is not null)
        {
            // Dos peticiones simultáneas con el mismo documento: la base de datos lo impide
            return Conflict("Ya existe un cliente con ese documento en este negocio.");
        }

        return CreatedAtAction(nameof(Listar), new { negocioId }, new { cliente.Id, cliente.Nombre });
    }
}