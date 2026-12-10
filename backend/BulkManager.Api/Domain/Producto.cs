namespace BulkManager.Api.Domain;

public class Producto
{
    public int Id { get; set; }
    public int NegocioId { get; set; }
    public Negocio Negocio { get; set; } = null!;
    public int CategoriaId { get; set; }
    public Categoria Categoria { get; set; } = null!;
    public string Nombre { get; set; } = string.Empty;
    public string? Descripcion { get; set; }
    public bool Activo { get; set; } = true;
    public DateTime CreadoEn { get; set; } = DateTime.UtcNow;

    public List<VarianteProducto> Variantes { get; set; } = [];
}