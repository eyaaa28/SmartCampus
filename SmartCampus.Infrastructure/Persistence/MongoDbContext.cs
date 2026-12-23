using MongoDB.Bson;
using MongoDB.Driver;
using SmartCampus.Core.Entities;

namespace SmartCampus.Infrastructure.Persistence;

public class MongoDbContext
{
    private readonly IMongoDatabase _database;

    public MongoDbContext(string connectionString, string databaseName)
    {
        MongoMappings.Register();

        var settings = MongoClientSettings.FromConnectionString(connectionString);
        settings.ServerSelectionTimeout = TimeSpan.FromSeconds(5);

        var client = new MongoClient(settings);
        _database = client.GetDatabase(databaseName);
    }

    public IMongoCollection<User> Users => _database.GetCollection<User>("users");
    public IMongoCollection<Building> Buildings => _database.GetCollection<Building>("buildings");
    public IMongoCollection<Space> Spaces => _database.GetCollection<Space>("spaces");
    public IMongoCollection<OccupancyRecord> OccupancyRecords => _database.GetCollection<OccupancyRecord>("occupancy_records");
    public IMongoCollection<CrowdReport> CrowdReports => _database.GetCollection<CrowdReport>("crowd_reports");
    public IMongoCollection<AuditLog> AuditLogs => _database.GetCollection<AuditLog>("audit_logs");

    public async Task PingAsync(CancellationToken cancellationToken = default)
    {
        await _database.RunCommandAsync<BsonDocument>(
            new BsonDocument("ping", 1),
            cancellationToken: cancellationToken);
    }
}
