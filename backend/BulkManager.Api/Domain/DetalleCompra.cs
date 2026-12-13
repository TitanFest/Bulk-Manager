namespace BulkManager.Api.Domain;

public class DetalleCompra
{
    public int Id { get; set; }
    public int NegocioId { get; set; }

    public int CompraProveedorId { get; set; }
    public CompraProveedor CompraProveedor { get; set; } = null!;

    public int VarianteProductoId { get; set; }
    public VarianteProducto VarianteProducto { get; set; } = null!;

    public int Cantidad { get; set; }

    // Costo de cada unidad en esta compra (base de la ganancia real)
    public decimal CostoUnitario { get; set; }
}