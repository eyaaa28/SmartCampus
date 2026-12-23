using MongoDB.Bson;
using MongoDB.Driver;
using SmartCampus.Core.DTOs;
using SmartCampus.Core.Entities;
using SmartCampus.Core.Enums;
using SmartCampus.Core.Interfaces;
using SmartCampus.Infrastructure.Persistence;

namespace SmartCampus.Infrastructure.Repositories;

public class CrowdReportRepository(MongoDbContext db) : ICrowdReportRepository
{
    public async Task<CrowdReport?> GetByIdAsync(string id, CancellationToken ct = default)
    {
        if (!ObjectId.TryParse(id, out _)) return null;
        return await db.CrowdReports.Find(x => x.Id == id).FirstOrDefaultAsync(ct);
    }

    public async Task<CrowdReport> CreateAsync(CrowdReport report, CancellationToken ct = default)
    {
        await db.CrowdReports.InsertOneAsync(report, cancellationToken: ct);
        return report;
    }

    public async Task<bool> HasPendingAsync(string userId, string spaceId, CancellationToken ct = default)
    {
        var count = await db.CrowdReports.CountDocumentsAsync(
            x => x.UserId == userId && x.SpaceId == spaceId && x.Status == ReportStatus.Pending,
            cancellationToken: ct);
        return count > 0;
    }

    public async Task<List<CrowdReport>> ListAsync(ReportFilter filter, CancellationToken ct = default)
    {
        var f = Builders<CrowdReport>.Filter;
        var filters = new List<FilterDefinition<CrowdReport>>();

        if (filter.Status is not null) filters.Add(f.Eq(x => x.Status, filter.Status.Value));

        if (!string.IsNullOrWhiteSpace(filter.SpaceId))
        {
            if (!ObjectId.TryParse(filter.SpaceId, out _)) return [];
            filters.Add(f.Eq(x => x.SpaceId, filter.SpaceId));
        }
        if (!string.IsNullOrWhiteSpace(filter.UserId))
        {
            if (!ObjectId.TryParse(filter.UserId, out _)) return [];
            filters.Add(f.Eq(x => x.UserId, filter.UserId));
        }

        var combined = filters.Count == 0 ? f.Empty : f.And(filters);
        var page = Math.Max(filter.Page, 1);
        var pageSize = Math.Clamp(filter.PageSize, 1, 200);

        return await db.CrowdReports.Find(combined)
            .SortByDescending(x => x.CreatedAt)
            .Skip((page - 1) * pageSize)
            .Limit(pageSize)
            .ToListAsync(ct);
    }

    public async Task<CrowdReport?> TryReviewAsync(
        string id, ReportStatus newStatus, string reviewerId, string? note, CancellationToken ct = default)
    {
        if (!ObjectId.TryParse(id, out _)) return null;

        var filter = Builders<CrowdReport>.Filter.And(
            Builders<CrowdReport>.Filter.Eq(x => x.Id, id),
            Builders<CrowdReport>.Filter.Eq(x => x.Status, ReportStatus.Pending));

        var update = Builders<CrowdReport>.Update
            .Set(x => x.Status, newStatus)
            .Set(x => x.ReviewedBy, reviewerId)
            .Set(x => x.ReviewedAt, DateTime.UtcNow)
            .Set(x => x.ReviewNote, note);

        return await db.CrowdReports.FindOneAndUpdateAsync(
            filter,
            update,
            new FindOneAndUpdateOptions<CrowdReport> { ReturnDocument = ReturnDocument.After },
            ct);
    }
}
