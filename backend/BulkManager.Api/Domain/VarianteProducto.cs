namespace BulkManager.Api.Domain;

public class VarianteProducto
{
    public int Id { get; set; }

    // Se repite aquí a propósito: permite que la base de datos garantice
    // que la variante y su producto son del mismo negocio.
    public int NegocioId { get; set; }

    public int ProductoId { get; set; }
    public Producto Producto { get; set; } = null!;

    public string? Sku { get; set; }
    public string Talla { get; set; } = string.Empty;
    public string Color { get; set; } = string.Empty;
    public decimal PrecioVenta { get; set; }
    public bool Activa { get; set; } = true;
    public DateTime CreadoEn { get; set; } = DateTime.UtcNow;
}