using MongoDB.Bson;
using MongoDB.Driver;
using SmartCampus.Core.Entities;
using SmartCampus.Core.Interfaces;
using SmartCampus.Infrastructure.Persistence;

namespace SmartCampus.Infrastructure.Repositories;

public class BuildingRepository(MongoDbContext db) : IBuildingRepository
{
    private const string DuplicateMessage = "Un bâtiment avec ce code existe déjà.";

    public async Task<Building?> GetByIdAsync(string id, CancellationToken ct = default)
    {
        if (!ObjectId.TryParse(id, out _)) return null;
        return await db.Buildings.Find(x => x.Id == id).FirstOrDefaultAsync(ct);
    }

    public async Task<List<Building>> ListAsync(bool onlyActive, CancellationToken ct = default)
    {
        var filter = onlyActive
            ? Builders<Building>.Filter.Eq(x => x.IsActive, true)
            : FilterDefinition<Building>.Empty;

        return await db.Buildings.Find(filter).SortBy(x => x.Name).ToListAsync(ct);
    }

    public async Task<Building> CreateAsync(Building building, CancellationToken ct = default)
    {
        await MongoErrors.WrapDuplicateAsync(
            () => db.Buildings.InsertOneAsync(building, cancellationToken: ct), DuplicateMessage);
        return building;
    }

    public async Task UpdateAsync(Building building, CancellationToken ct = default)
    {
        await MongoErrors.WrapDuplicateAsync(
            () => db.Buildings.ReplaceOneAsync(x => x.Id == building.Id, building, cancellationToken: ct),
            DuplicateMessage);
    }
}
