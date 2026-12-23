using MongoDB.Driver;
using SmartCampus.Core.Entities;

namespace SmartCampus.Infrastructure.Persistence;

public static class MongoIndexes
{
    public static async Task EnsureIndexesAsync(this MongoDbContext db, CancellationToken ct = default)
    {
        var unique = new CreateIndexOptions { Unique = true };

        await db.Users.Indexes.CreateOneAsync(
            new CreateIndexModel<User>(Builders<User>.IndexKeys.Ascending(x => x.Email), unique),
            cancellationToken: ct);

        await db.Buildings.Indexes.CreateOneAsync(
            new CreateIndexModel<Building>(Builders<Building>.IndexKeys.Ascending(x => x.Code), unique),
            cancellationToken: ct);

        await db.Spaces.Indexes.CreateManyAsync(
        [
            new CreateIndexModel<Space>(Builders<Space>.IndexKeys.Ascending(x => x.Code), unique),
            new CreateIndexModel<Space>(Builders<Space>.IndexKeys
                .Ascending(x => x.BuildingId).Ascending(x => x.Type))
        ], ct);

        await db.OccupancyRecords.Indexes.CreateOneAsync(
            new CreateIndexModel<OccupancyRecord>(Builders<OccupancyRecord>.IndexKeys
                .Ascending(x => x.SpaceId).Descending(x => x.ObservedAt)),
            cancellationToken: ct);

        await db.CrowdReports.Indexes.CreateOneAsync(
            new CreateIndexModel<CrowdReport>(Builders<CrowdReport>.IndexKeys
                .Ascending(x => x.Status).Descending(x => x.CreatedAt)),
            cancellationToken: ct);
    }
}
