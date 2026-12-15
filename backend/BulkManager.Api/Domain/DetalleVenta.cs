namespace BulkManager.Api.Domain;

public enum TipoDescuento
{
    Ninguno = 1,
    Valor = 2,        // pesos de descuento (por prenda en la línea; del total en la venta)
    Porcentaje = 3    // porcentaje de 0 a 100
}

public class DetalleVenta
{
    public int Id { get; set; }
    public int NegocioId { get; set; }

    public int VentaId { get; set; }
    public Venta Venta { get; set; } = null!;

    public int VarianteProductoId { get; set; }
    public VarianteProducto VarianteProducto { get; set; } = null!;

    public int Cantidad { get; set; }

    // Foto del precio objetivo de la variante en el momento de la venta
    public decimal PrecioLista { get; set; }

    // Descuento de la línea. Si es Valor: pesos por prenda; si es Porcentaje: 0 a 100.
    public TipoDescuento TipoDescuento { get; set; } = TipoDescuento.Ninguno;
    public decimal ValorDescuento { get; set; }
    public string? MotivoDescuento { get; set; }

    // Precio de cada prenda después del descuento de la línea
    public decimal PrecioFinalUnitario { get; set; }

    // Parte del descuento total de la venta que le tocó a esta línea (en pesos, todas las prendas)
    public decimal DescuentoVentaAsignado { get; set; }

    // Lo realmente cobrado por la línea:
    // PrecioFinalUnitario * Cantidad - DescuentoVentaAsignado.
    // La ganancia se calcula siempre sobre este valor.
}