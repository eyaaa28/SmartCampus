using System.ComponentModel.DataAnnotations;
using SmartCampus.Core.Enums;

namespace SmartCampus.Core.DTOs;

public class CrowdReportRequest
{
    [Required]
    public string SpaceId { get; set; } = string.Empty;

    public OccupancyLevel ReportedLevel { get; set; }

    [Range(0, 100000)]
    public int? ReportedCount { get; set; }

    [StringLength(300)]
    public string? Comment { get; set; }
}

public class ReviewRequest
{
    [StringLength(300)]
    public string? Note { get; set; }
}

public class ReportFilter
{
    public ReportStatus? Status { get; set; }
    public string? SpaceId { get; set; }
    public string? UserId { get; set; }
    public int Page { get; set; } = 1;
    public int PageSize { get; set; } = 50;
}

public record CrowdReportDto(
    string Id,
    string SpaceId,
    string UserId,
    OccupancyLevel ReportedLevel,
    int? ReportedCount,
    string? Comment,
    ReportStatus Status,
    string? ReviewedBy,
    DateTime? ReviewedAt,
    string? ReviewNote,
    DateTime CreatedAt);
