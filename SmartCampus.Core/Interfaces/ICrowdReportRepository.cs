using SmartCampus.Core.DTOs;
using SmartCampus.Core.Entities;
using SmartCampus.Core.Enums;

namespace SmartCampus.Core.Interfaces;

public interface ICrowdReportRepository
{
    Task<CrowdReport?> GetByIdAsync(string id, CancellationToken ct = default);
    Task<CrowdReport> CreateAsync(CrowdReport report, CancellationToken ct = default);
    Task<bool> HasPendingAsync(string userId, string spaceId, CancellationToken ct = default);
    Task<List<CrowdReport>> ListAsync(ReportFilter filter, CancellationToken ct = default);

    /// <summary>
    /// Passe un signalement de « En attente » à Accepté ou Rejeté.
    /// Renvoie null s'il a déjà été traité (protection contre les doubles validations).
    /// </summary>
    Task<CrowdReport?> TryReviewAsync(
        string id, ReportStatus newStatus, string reviewerId, string? note, CancellationToken ct = default);
}
