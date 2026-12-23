using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using SmartCampus.Core.DTOs;
using SmartCampus.Core.Interfaces;

namespace SmartCampus.Api.Controllers;

[ApiController]
[Route("api/spaces/{spaceId}/recommendations")]
[Authorize]
public class RecommendationsController(IRecommendationService recommendations) : ControllerBase
{
    [HttpGet]
    public async Task<ActionResult<RecommendationDto>> Get(
        string spaceId,
        [FromQuery] int days = 28,
        [FromQuery] int minObservations = 3,
        [FromQuery] int limit = 5,
        CancellationToken ct = default)
        => Ok(await recommendations.GetAsync(spaceId, days, minObservations, limit, ct));
}
