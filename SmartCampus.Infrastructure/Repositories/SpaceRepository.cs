using System.Text.RegularExpressions;
using MongoDB.Bson;
using MongoDB.Driver;
using SmartCampus.Core.DTOs;
using SmartCampus.Core.Entities;
using SmartCampus.Core.Interfaces;
using SmartCampus.Infrastructure.Persistence;

namespace SmartCampus.Infrastructure.Repositories;

public class SpaceRepository(MongoDbContext db) : ISpaceRepository
{
    private const string DuplicateMessage = "Un espace avec ce code existe déjà.";

    public async Task<Space?> GetByIdAsync(string id, CancellationToken ct = default)
    {
        if (!ObjectId.TryParse(id, out _)) return null;
        return await db.Spaces.Find(x => x.Id == id).FirstOrDefaultAsync(ct);
    }

    public async Task<List<Space>> SearchAsync(SpaceFilter filter, CancellationToken ct = default)
    {
        var f = Builders<Space>.Filter;
        var filters = new List<FilterDefinition<Space>>();

        if (!string.IsNullOrWhiteSpace(filter.BuildingId))
        {
            if (!ObjectId.TryParse(filter.BuildingId, out _)) return [];
            filters.Add(f.Eq(x => x.BuildingId, filter.BuildingId));
        }
        if (filter.Type is not null) filters.Add(f.Eq(x => x.Type, filter.Type.Value));
        if (filter.Status is not null) filters.Add(f.Eq(x => x.Status, filter.Status.Value));
        if (filter.Floor is not null) filters.Add(f.Eq(x => x.Floor, filter.Floor.Value));
        if (filter.MinCapacity is not null) filters.Add(f.Gte(x => x.Capacity, filter.MinCapacity.Value));
        if (!string.IsNullOrWhiteSpace(filter.Text))
        {
            var regex = new BsonRegularExpression(Regex.Escape(filter.Text.Trim()), "i");
            filters.Add(f.Or(f.Regex(x => x.Name, regex), f.Regex(x => x.Code, regex)));
        }

        var combined = filters.Count == 0 ? f.Empty : f.And(filters);
        var page = Math.Max(filter.Page, 1);
        var pageSize = Math.Clamp(filter.PageSize, 1, 200);

        return await db.Spaces.Find(combined)
            .SortBy(x => x.Name)
            .Skip((page - 1) * pageSize)
            .Limit(pageSize)
            .ToListAsync(ct);
    }

    public async Task<Space> CreateAsync(Space space, CancellationToken ct = default)
    {
        await MongoErrors.WrapDuplicateAsync(
            () => db.Spaces.InsertOneAsync(space, cancellationToken: ct), DuplicateMessage);
        return space;
    }

    public async Task UpdateAsync(Space space, CancellationToken ct = default)
    {
        space.UpdatedAt = DateTime.UtcNow;
        await MongoErrors.WrapDuplicateAsync(
            () => db.Spaces.ReplaceOneAsync(x => x.Id == space.Id, space, cancellationToken: ct),
            DuplicateMessage);
    }
}
