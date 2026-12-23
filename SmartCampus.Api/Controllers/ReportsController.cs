using System.Security.Claims;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using SmartCampus.Core.DTOs;
using SmartCampus.Core.Interfaces;

namespace SmartCampus.Api.Controllers;

[ApiController]
[Route("api/reports")]
[Authorize]
public class ReportsController(IReportService reports) : ControllerBase
{
    private string CurrentUserId => User.FindFirstValue(ClaimTypes.NameIdentifier)!;

    // Tout utilisateur connecté peut signaler l'affluence d'un espace.
    [HttpPost]
    public async Task<ActionResult<CrowdReportDto>> Create(
        CrowdReportRequest request, CancellationToken ct)
    {
        var created = await reports.CreateAsync(CurrentUserId, request, ct);
        return StatusCode(StatusCodes.Status201Created, created);
    }

    // Mes propres signalements.
    [HttpGet("mine")]
    public async Task<ActionResult<List<CrowdReportDto>>> Mine(
        [FromQuery] ReportFilter filter, CancellationToken ct)
        => Ok(await reports.ListMineAsync(CurrentUserId, filter, ct));

    // File de modération : réservée au responsable et à l'administrateur.
    [HttpGet]
    [Authorize(Roles = "Admin,CampusManager")]
    public async Task<ActionResult<List<CrowdReportDto>>> List(
        [FromQuery] ReportFilter filter, CancellationToken ct)
        => Ok(await reports.ListAsync(filter, ct));

    [HttpPost("{id}/accept")]
    [Authorize(Roles = "Admin,CampusManager")]
    public async Task<ActionResult<CrowdReportDto>> Accept(string id, CancellationToken ct)
        => Ok(await reports.AcceptAsync(id, CurrentUserId, ct));

    [HttpPost("{id}/reject")]
    [Authorize(Roles = "Admin,CampusManager")]
    public async Task<ActionResult<CrowdReportDto>> Reject(
        string id, ReviewRequest request, CancellationToken ct)
        => Ok(await reports.RejectAsync(id, CurrentUserId, request, ct));
}
