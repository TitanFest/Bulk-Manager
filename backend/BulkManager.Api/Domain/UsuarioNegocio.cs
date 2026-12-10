namespace BulkManager.Api.Domain;

public enum RolNegocio
{
    Propietario = 1,
    Empleado = 2
}

public class UsuarioNegocio
{
    public string UsuarioId { get; set; } = string.Empty;
    public Usuario Usuario { get; set; } = null!;
    public int NegocioId { get; set; }
    public Negocio Negocio { get; set; } = null!;
    public RolNegocio Rol { get; set; }
}