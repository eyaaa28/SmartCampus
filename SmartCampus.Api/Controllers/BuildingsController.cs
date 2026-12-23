using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using SmartCampus.Core.DTOs;
using SmartCampus.Core.Interfaces;

namespace SmartCampus.Api.Controllers;

[ApiController]
[Route("api/buildings")]
[Authorize]
public class BuildingsController(IBuildingService buildings) : ControllerBase
{
    [HttpGet]
    public async Task<ActionResult<List<BuildingDto>>> List(
        [FromQuery] bool includeInactive, CancellationToken ct)
    {
        var canSeeInactive = User.IsInRole("Admin") || User.IsInRole("CampusManager");
        var onlyActive = !(includeInactive && canSeeInactive);
        return Ok(await buildings.ListAsync(onlyActive, ct));
    }

    [HttpGet("{id}")]
    public async Task<ActionResult<BuildingDto>> Get(string id, CancellationToken ct)
        => Ok(await buildings.GetAsync(id, ct));

    [HttpPost]
    [Authorize(Roles = "Admin")]
    public async Task<ActionResult<BuildingDto>> Create(BuildingRequest request, CancellationToken ct)
    {
        var created = await buildings.CreateAsync(request, ct);
        return CreatedAtAction(nameof(Get), new { id = created.Id }, created);
    }

    [HttpPut("{id}")]
    [Authorize(Roles = "Admin")]
    public async Task<ActionResult<BuildingDto>> Update(
        string id, BuildingRequest request, CancellationToken ct)
        => Ok(await buildings.UpdateAsync(id, request, ct));
}
