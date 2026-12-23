using System.Globalization;
using SmartCampus.Core.DTOs;
using SmartCampus.Core.Entities;
using SmartCampus.Core.Enums;
using SmartCampus.Core.Exceptions;
using SmartCampus.Core.Interfaces;

namespace SmartCampus.Core.Services;

public class ReportService(
    ICrowdReportRepository reports,
    ISpaceRepository spaces,
    IUserRepository users,
    IOccupancyRepository occupancy,
    IAuditLogRepository audit) : IReportService
{
    public async Task<CrowdReportDto> CreateAsync(
        string userId, CrowdReportRequest request, CancellationToken ct = default)
    {
        if (request.ReportedLevel == OccupancyLevel.Unknown)
            throw new BusinessException(ErrorKind.Validation,
                "Choisissez un niveau d'affluence : Low, Moderate, High ou Full.");

        var user = await users.GetByIdAsync(userId, ct);
        if (user is null || !user.IsActive)
            throw new BusinessException(ErrorKind.Forbidden, "Compte inactif ou introuvable.");

        var space = await spaces.GetByIdAsync(request.SpaceId, ct)
            ?? throw new BusinessException(ErrorKind.NotFound, "Espace introuvable.");

        if (space.Status != SpaceStatus.Open)
            throw new BusinessException(ErrorKind.Conflict, "Cet espace n'est pas ouvert : signalement impossible.");

        if (request.ReportedCount > space.Capacity)
            throw new BusinessException(ErrorKind.Validation,
                $"Le nombre de personnes ne peut pas dépasser la capacité ({space.Capacity}).");

        if (await reports.HasPendingAsync(userId, space.Id, ct))
            throw new BusinessException(ErrorKind.Conflict,
                "Vous avez déjà un signalement en attente pour cet espace.");

        var report = new CrowdReport
        {
            SpaceId = space.Id,
            UserId = userId,
            ReportedLevel = request.ReportedLevel,
            ReportedCount = request.ReportedCount,
            Comment = string.IsNullOrWhiteSpace(request.Comment) ? null : request.Comment.Trim()
        };

        await reports.CreateAsync(report, ct);
        return ToDto(report);
    }

    public async Task<List<CrowdReportDto>> ListAsync(ReportFilter filter, CancellationToken ct = default)
    {
        var list = await reports.ListAsync(filter, ct);
        return list.Select(ToDto).ToList();
    }

    public async Task<List<CrowdReportDto>> ListMineAsync(
        string userId, ReportFilter filter, CancellationToken ct = default)
    {
        filter.UserId = userId;
        return await ListAsync(filter, ct);
    }

    public async Task<CrowdReportDto> AcceptAsync(string id, string reviewerId, CancellationToken ct = default)
    {
        var report = await reports.GetByIdAsync(id, ct)
            ?? throw new BusinessException(ErrorKind.NotFound, "Signalement introuvable.");

        if (report.Status != ReportStatus.Pending)
            throw new BusinessException(ErrorKind.Conflict, "Ce signalement a déjà été traité.");

        var space = await spaces.GetByIdAsync(report.SpaceId, ct)
            ?? throw new BusinessException(ErrorKind.NotFound, "L'espace de ce signalement n'existe plus.");

        var (rate, level) = report.ReportedCount is int count
            ? OccupancyCalculator.FromCount(count, space.Capacity)
            : (OccupancyCalculator.RateFromLevel(report.ReportedLevel), report.ReportedLevel);

        var reviewed = await reports.TryReviewAsync(id, ReportStatus.Accepted, reviewerId, null, ct)
            ?? throw new BusinessException(ErrorKind.Conflict, "Ce signalement a déjà été traité.");

        await occupancy.CreateAsync(new OccupancyRecord
        {
            SpaceId = space.Id,
            ReportId = reviewed.Id,
            SourceUserId = reviewed.UserId,
            OccupancyCount = reviewed.ReportedCount,
            Capacity = space.Capacity,
            OccupancyRate = rate,
            Level = level,
            Source = RecordSource.ValidatedReport,
            ObservedAt = reviewed.CreatedAt,
            IsValidated = true
        }, ct);

        await audit.CreateAsync(new AuditLog
        {
            ActorUserId = reviewerId,
            Action = "report.accepted",
            EntityType = "CrowdReport",
            EntityId = reviewed.Id,
            Details = new Dictionary<string, string>
            {
                ["spaceId"] = space.Id,
                ["level"] = level.ToString(),
                ["rate"] = rate.ToString(CultureInfo.InvariantCulture)
            }
        }, ct);

        return ToDto(reviewed);
    }

    public async Task<CrowdReportDto> RejectAsync(
        string id, string reviewerId, ReviewRequest request, CancellationToken ct = default)
    {
        var note = request.Note?.Trim();
        if (string.IsNullOrEmpty(note))
            throw new BusinessException(ErrorKind.Validation, "Un motif est obligatoire pour rejeter un signalement.");

        var report = await reports.GetByIdAsync(id, ct)
            ?? throw new BusinessException(ErrorKind.NotFound, "Signalement introuvable.");

        if (report.Status != ReportStatus.Pending)
            throw new BusinessException(ErrorKind.Conflict, "Ce signalement a déjà été traité.");

        var reviewed = await reports.TryReviewAsync(id, ReportStatus.Rejected, reviewerId, note, ct)
            ?? throw new BusinessException(ErrorKind.Conflict, "Ce signalement a déjà été traité.");

        await audit.CreateAsync(new AuditLog
        {
            ActorUserId = reviewerId,
            Action = "report.rejected",
            EntityType = "CrowdReport",
            EntityId = reviewed.Id,
            Details = new Dictionary<string, string>
            {
                ["spaceId"] = reviewed.SpaceId,
                ["note"] = note
            }
        }, ct);

        return ToDto(reviewed);
    }

    private static CrowdReportDto ToDto(CrowdReport r) => new(
        r.Id, r.SpaceId, r.UserId, r.ReportedLevel, r.ReportedCount, r.Comment,
        r.Status, r.ReviewedBy, r.ReviewedAt, r.ReviewNote, r.CreatedAt);
}
