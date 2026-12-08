using BulkManager.Api.Data;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace BulkManager.Api.Controllers;

[ApiController]
[Route("api/[controller]")]
public class NegociosController(AppDbContext db) : ControllerBase
{
    [HttpGet]
    public async Task<IActionResult> Listar()
    {
        var negocios = await db.Negocios
            .Where(n => n.Activo)
            .OrderBy(n => n.Nombre)
            .Select(n => new { n.Id, n.Nombre })
            .ToListAsync();

        return Ok(negocios);
    }
}