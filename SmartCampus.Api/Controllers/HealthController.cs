using Microsoft.AspNetCore.Mvc;
using SmartCampus.Infrastructure.Persistence;

namespace SmartCampus.Api.Controllers;

[ApiController]
[Route("api/[controller]")]
public class HealthController(MongoDbContext db) : ControllerBase
{
    [HttpGet("db")]
    public async Task<IActionResult> CheckDatabase(CancellationToken cancellationToken)
    {
        try
        {
            await db.PingAsync(cancellationToken);
            return Ok(new { status = "ok", message = "Connexion à MongoDB réussie" });
        }
        catch (Exception ex)
        {
            return StatusCode(503, new { status = "error", message = ex.Message });
        }
    }
}
