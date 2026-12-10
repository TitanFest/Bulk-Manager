using BulkManager.Api.Domain;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;

namespace BulkManager.Api.Data;

public static class DbSeeder
{
    public static async Task SembrarUsuarioDesarrolloAsync(IServiceProvider services, IConfiguration config)
    {
        var email = config["Seed:Email"];
        var password = config["Seed:Password"];
        if (string.IsNullOrWhiteSpace(email) || string.IsNullOrWhiteSpace(password)) return;

        var userManager = services.GetRequiredService<UserManager<Usuario>>();
        var db = services.GetRequiredService<AppDbContext>();

        var usuario = await userManager.FindByEmailAsync(email);
        if (usuario is null)
        {
            usuario = new Usuario
            {
                UserName = email,
                Email = email,
                NombreCompleto = "Usuario de desarrollo",
                EmailConfirmed = true
            };

            var result = await userManager.CreateAsync(usuario, password);
            if (!result.Succeeded)
                throw new InvalidOperationException(
                    string.Join("; ", result.Errors.Select(e => e.Description)));
        }

        foreach (var negocioId in new[] { 1, 2 })
        {
            var existe = await db.UsuariosNegocios
                .AnyAsync(un => un.UsuarioId == usuario.Id && un.NegocioId == negocioId);

            if (!existe)
                db.UsuariosNegocios.Add(new UsuarioNegocio
                {
                    UsuarioId = usuario.Id,
                    NegocioId = negocioId,
                    Rol = RolNegocio.Propietario
                });
        }

        await db.SaveChangesAsync();
    }
}