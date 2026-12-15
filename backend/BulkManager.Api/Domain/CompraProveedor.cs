namespace BulkManager.Api.Domain;

public enum EstadoCompra
{
    Pedida = 1,       // registrada, aún no llega; no suma al inventario
    Recibida = 2,     // llegó; suma al inventario y crea el lote
    NoRecibida = 3,   // se perdió (robo o extravío); el dinero se da por perdido
    Cancelada = 4,    // se canceló; el dinero se devuelve
    Anulada = 5       // corrección de un error de digitación
}

public class CompraProveedor
{
    public int Id { get; set; }
    public int NegocioId { get; set; }

    public int ProveedorId { get; set; }
    public Proveedor Proveedor { get; set; } = null!;

    // Día en que se hizo el pedido
    public DateOnly Fecha { get; set; }

    // Día en que llegó (solo cuando el estado es Recibida)
    public DateOnly? FechaRecepcion { get; set; }

    // Total pagado por el domicilio de todo el pedido (0 si no hubo o aún no se sabe).
    // Se reparte en partes iguales entre todas las prendas del pedido.
    public decimal CostoEnvio { get; set; }

    public string? Notas { get; set; }
    public EstadoCompra Estado { get; set; } = EstadoCompra.Pedida;

    // Trazabilidad: quién registró la compra y cuándo
    public string CreadoPorUsuarioId { get; set; } = string.Empty;
    public DateTime CreadoEn { get; set; } = DateTime.UtcNow;

    public List<DetalleCompra> Detalles { get; set; } = [];
}