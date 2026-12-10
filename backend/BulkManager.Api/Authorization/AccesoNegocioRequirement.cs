using System.Security.Claims;
using BulkManager.Api.Data;
using Microsoft.AspNetCore.Authorization;
using Microsoft.EntityFrameworkCore;

namespace BulkManager.Api.Authorization;

public class AccesoNegocioRequirement : IAuthorizationRequirement { }

public class AccesoNegocioHandler(AppDbContext db, IHttpContextAccessor httpContextAccessor)
    : AuthorizationHandler<AccesoNegocioRequirement>
{
    protected override async Task HandleRequirementAsync(
        AuthorizationHandlerContext context, AccesoNegocioRequirement requirement)
    {
        var usuarioId = context.User.FindFirstValue(ClaimTypes.NameIdentifier);
        var httpContext = httpContextAccessor.HttpContext;
        if (usuarioId is null || httpContext is null) return;

        // Lee el {negocioId} de la URL
        if (!httpContext.Request.RouteValues.TryGetValue("negocioId", out var valor)
            || !int.TryParse(valor?.ToString(), out var negocioId))
            return;

        var tieneAcceso = await db.UsuariosNegocios
            .AnyAsync(un => un.UsuarioId == usuarioId && un.NegocioId == negocioId);

        // Si no llama a Succeed, la petición se rechaza con 403
        if (tieneAcceso) context.Succeed(requirement);
    }
}