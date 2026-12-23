using System.Security.Claims;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using SmartCampus.Core.DTOs;
using SmartCampus.Core.Interfaces;

namespace SmartCampus.Api.Controllers;

[ApiController]
[Route("api/users")]
[Authorize(Roles = "Admin")]
public class UsersController(IUserService users) : ControllerBase
{
    private string CurrentUserId => User.FindFirstValue(ClaimTypes.NameIdentifier)!;

    [HttpGet]
    public async Task<ActionResult<List<UserAdminDto>>> List(CancellationToken ct)
        => Ok(await users.ListAsync(ct));

    [HttpPut("{id}/role")]
    public async Task<ActionResult<UserAdminDto>> UpdateRole(
        string id, UpdateRoleRequest request, CancellationToken ct)
        => Ok(await users.UpdateRoleAsync(CurrentUserId, id, request.Role!.Value, ct));

    [HttpPut("{id}/status")]
    public async Task<ActionResult<UserAdminDto>> UpdateStatus(
        string id, UpdateStatusRequest request, CancellationToken ct)
        => Ok(await users.SetActiveAsync(CurrentUserId, id, request.IsActive!.Value, ct));
}
