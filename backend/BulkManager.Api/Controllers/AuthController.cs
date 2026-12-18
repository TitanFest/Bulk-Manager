using BulkManager.Api.Data;
using BulkManager.Api.Domain;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace BulkManager.Api.Controllers;

public record LoginRequest(string Email, string Password);
public record CambiarClaveRequest(string ClaveActual, string ClaveNueva);

[ApiController]
[Route("api/auth")]
public class AuthController(
    SignInManager<Usuario> signInManager,
    UserManager<Usuario> userManager,
    AppDbContext db) : ControllerBase
{
    [HttpPost("login")]
    public async Task<IActionResult> Login(LoginRequest request)
    {
        var usuario = await userManager.FindByEmailAsync(request.Email);

        // Mismo mensaje en todos los fallos: no revelamos si el correo existe
        if (usuario is null || !usuario.Activo)
            return Unauthorized("Credenciales inválidas.");

        var result = await signInManager.PasswordSignInAsync(
            usuario, request.Password, isPersistent: true, lockoutOnFailure: true);

        if (!result.Succeeded)
            return Unauthorized("Credenciales inválidas.");

        return Ok();
    }

    [HttpPost("logout")]
    public async Task<IActionResult> Logout()
    {
        await signInManager.SignOutAsync();
        return Ok();
    }


    [Authorize]
    [HttpPost("cambiar-clave")]
    public async Task<IActionResult> CambiarClave(CambiarClaveRequest request)
    {
        var usuario = await userManager.GetUserAsync(User);
        if (usuario is null) return Unauthorized();

        var result = await userManager.ChangePasswordAsync(
            usuario, request.ClaveActual, request.ClaveNueva);

        if (!result.Succeeded)
            return BadRequest(string.Join(" ", result.Errors.Select(e => e.Description)));

        return Ok();
    }

    [Authorize]
    [HttpGet("me")]
    public async Task<IActionResult> Me()
    {
        var usuario = await userManager.GetUserAsync(User);
        if (usuario is null) return Unauthorized();

        var accesos = await db.UsuariosNegocios
            .Where(un => un.UsuarioId == usuario.Id)
            .Select(un => new { un.NegocioId, Negocio = un.Negocio.Nombre, un.Rol })
            .ToListAsync();

        var negocios = accesos.Select(a => new { a.NegocioId, a.Negocio, Rol = a.Rol.ToString() });

        return Ok(new { usuario.Id, usuario.Email, usuario.NombreCompleto, Negocios = negocios });
    }
}