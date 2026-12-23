using MongoDB.Bson;
using MongoDB.Driver;
using SmartCampus.Core.Entities;
using SmartCampus.Core.Interfaces;
using SmartCampus.Infrastructure.Persistence;

namespace SmartCampus.Infrastructure.Repositories;

public class UserRepository(MongoDbContext db) : IUserRepository
{
    public async Task<User?> GetByIdAsync(string id, CancellationToken ct = default)
    {
        if (!ObjectId.TryParse(id, out _)) return null;
        return await db.Users.Find(x => x.Id == id).FirstOrDefaultAsync(ct);
    }

    public async Task<User?> GetByEmailAsync(string email, CancellationToken ct = default)
    {
        var normalized = email.Trim().ToLowerInvariant();
        return await db.Users.Find(x => x.Email == normalized).FirstOrDefaultAsync(ct);
    }

    public async Task<List<User>> ListAsync(CancellationToken ct = default)
    {
        return await db.Users.Find(FilterDefinition<User>.Empty)
            .SortBy(x => x.FullName)
            .ToListAsync(ct);
    }

    public async Task<User> CreateAsync(User user, CancellationToken ct = default)
    {
        user.Email = user.Email.Trim().ToLowerInvariant();
        await MongoErrors.WrapDuplicateAsync(
            () => db.Users.InsertOneAsync(user, cancellationToken: ct),
            "Un compte existe déjà avec cet e-mail.");
        return user;
    }

    public async Task UpdateAsync(User user, CancellationToken ct = default)
    {
        user.UpdatedAt = DateTime.UtcNow;
        await MongoErrors.WrapDuplicateAsync(
            () => db.Users.ReplaceOneAsync(x => x.Id == user.Id, user, cancellationToken: ct),
            "Un compte existe déjà avec cet e-mail.");
    }
}
