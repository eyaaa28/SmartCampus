using System.Security.Claims;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using SmartCampus.Core.DTOs;
using SmartCampus.Core.Interfaces;

namespace SmartCampus.Api.Controllers;

[ApiController]
[Route("api/spaces/{spaceId}/occupancy")]
[Authorize]
public class OccupancyController(IOccupancyService occupancy) : ControllerBase
{
    [HttpGet("current")]
    public async Task<ActionResult<OccupancyDto>> Current(string spaceId, CancellationToken ct)
        => Ok(await occupancy.GetCurrentAsync(spaceId, ct));

    [HttpGet("history")]
    public async Task<ActionResult<List<OccupancyDto>>> History(
        string spaceId, [FromQuery] DateTime? from, [FromQuery] DateTime? to,
        [FromQuery] int limit = 100, CancellationToken ct = default)
        => Ok(await occupancy.GetHistoryAsync(spaceId, from, to, limit, ct));

    // Mise à jour manuelle de l'occupation par le responsable ou l'administrateur.
    [HttpPost]
    [Authorize(Roles = "Admin,CampusManager")]
    public async Task<ActionResult<OccupancyDto>> RecordManual(
        string spaceId, ManualOccupancyRequest request, CancellationToken ct)
    {
        var userId = User.FindFirstValue(ClaimTypes.NameIdentifier)!;
        var created = await occupancy.RecordManualAsync(spaceId, userId, request, ct);
        return StatusCode(StatusCodes.Status201Created, created);
    }
}
