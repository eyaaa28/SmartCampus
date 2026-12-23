using MongoDB.Bson;
using MongoDB.Driver;
using SmartCampus.Core.Entities;
using SmartCampus.Core.Interfaces;
using SmartCampus.Infrastructure.Persistence;

namespace SmartCampus.Infrastructure.Repositories;

public class OccupancyRepository(MongoDbContext db) : IOccupancyRepository
{
    private const int AnalysisLimit = 20000;

    public async Task<OccupancyRecord> CreateAsync(OccupancyRecord record, CancellationToken ct = default)
    {
        await db.OccupancyRecords.InsertOneAsync(record, cancellationToken: ct);
        return record;
    }

    public async Task<OccupancyRecord?> GetLatestAsync(string spaceId, CancellationToken ct = default)
    {
        if (!ObjectId.TryParse(spaceId, out _)) return null;

        return await db.OccupancyRecords
            .Find(x => x.SpaceId == spaceId && x.IsValidated)
            .SortByDescending(x => x.ObservedAt)
            .FirstOrDefaultAsync(ct);
    }

    public async Task<List<OccupancyRecord>> ListAsync(
        string spaceId, DateTime? from, DateTime? to, int limit, CancellationToken ct = default)
    {
        if (!ObjectId.TryParse(spaceId, out _)) return [];

        var f = Builders<OccupancyRecord>.Filter;
        var filters = new List<FilterDefinition<OccupancyRecord>>
        {
            f.Eq(x => x.SpaceId, spaceId),
            f.Eq(x => x.IsValidated, true)
        };
        if (from is not null) filters.Add(f.Gte(x => x.ObservedAt, from.Value));
        if (to is not null) filters.Add(f.Lte(x => x.ObservedAt, to.Value));

        return await db.OccupancyRecords.Find(f.And(filters))
            .SortByDescending(x => x.ObservedAt)
            .Limit(Math.Clamp(limit, 1, 500))
            .ToListAsync(ct);
    }

    public async Task<List<OccupancyRecord>> ListAllAsync(
        string? spaceId, DateTime from, DateTime to, CancellationToken ct = default)
    {
        var f = Builders<OccupancyRecord>.Filter;
        var filters = new List<FilterDefinition<OccupancyRecord>>
        {
            f.Eq(x => x.IsValidated, true),
            f.Gte(x => x.ObservedAt, from),
            f.Lte(x => x.ObservedAt, to)
        };

        if (!string.IsNullOrWhiteSpace(spaceId))
        {
            if (!ObjectId.TryParse(spaceId, out _)) return [];
            filters.Add(f.Eq(x => x.SpaceId, spaceId));
        }

        return await db.OccupancyRecords.Find(f.And(filters))
            .SortBy(x => x.ObservedAt)
            .Limit(AnalysisLimit)
            .ToListAsync(ct);
    }
}
