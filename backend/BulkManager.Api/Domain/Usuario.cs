using Microsoft.AspNetCore.Identity;

namespace BulkManager.Api.Domain;

public class Usuario : IdentityUser
{
    public string NombreCompleto { get; set; } = string.Empty;
    public bool Activo { get; set; } = true;
}