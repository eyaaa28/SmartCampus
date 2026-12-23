using Microsoft.Extensions.DependencyInjection;
using SmartCampus.Core.Interfaces;
using SmartCampus.Infrastructure.Persistence;
using SmartCampus.Infrastructure.Repositories;

namespace SmartCampus.Infrastructure.Extensions;

public static class ServiceCollectionExtensions
{
    public static IServiceCollection AddInfrastructure(
        this IServiceCollection services,
        string connectionString,
        string databaseName)
    {
        services.AddSingleton(new MongoDbContext(connectionString, databaseName));

        services.AddScoped<IUserRepository, UserRepository>();
        services.AddScoped<IBuildingRepository, BuildingRepository>();
        services.AddScoped<ISpaceRepository, SpaceRepository>();
        services.AddScoped<ICrowdReportRepository, CrowdReportRepository>();
        services.AddScoped<IOccupancyRepository, OccupancyRepository>();
        services.AddScoped<IAuditLogRepository, AuditLogRepository>();

        return services;
    }
}
