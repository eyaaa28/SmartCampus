using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using SmartCampus.Core.DTOs;
using SmartCampus.Core.Interfaces;

namespace SmartCampus.Api.Controllers;

[ApiController]
[Route("api/statistics")]
[Authorize(Roles = "Admin,CampusManager")]
public class StatisticsController(IStatisticsService statistics) : ControllerBase
{
    [HttpGet("occupancy")]
    public async Task<ActionResult<StatisticsDto>> Occupancy(
        [FromQuery] int days = 7,
        [FromQuery] string? buildingId = null,
        CancellationToken ct = default)
        => Ok(await statistics.GetAsync(days, buildingId, ct));
}
