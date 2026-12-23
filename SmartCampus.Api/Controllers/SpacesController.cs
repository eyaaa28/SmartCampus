using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using SmartCampus.Core.DTOs;
using SmartCampus.Core.Interfaces;

namespace SmartCampus.Api.Controllers;

[ApiController]
[Route("api/spaces")]
[Authorize]
public class SpacesController(ISpaceService spaces) : ControllerBase
{
    [HttpGet]
    public async Task<ActionResult<List<SpaceDto>>> Search(
        [FromQuery] SpaceFilter filter, CancellationToken ct)
        => Ok(await spaces.SearchAsync(filter, ct));

    [HttpGet("{id}")]
    public async Task<ActionResult<SpaceDto>> Get(string id, CancellationToken ct)
        => Ok(await spaces.GetAsync(id, ct));

    [HttpPost]
    [Authorize(Roles = "Admin")]
    public async Task<ActionResult<SpaceDto>> Create(SpaceRequest request, CancellationToken ct)
    {
        var created = await spaces.CreateAsync(request, ct);
        return CreatedAtAction(nameof(Get), new { id = created.Id }, created);
    }

    [HttpPut("{id}")]
    [Authorize(Roles = "Admin,CampusManager")]
    public async Task<ActionResult<SpaceDto>> Update(
        string id, SpaceRequest request, CancellationToken ct)
        => Ok(await spaces.UpdateAsync(id, request, ct));
}
