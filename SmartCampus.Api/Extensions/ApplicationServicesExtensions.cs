using SmartCampus.Core.Interfaces;
using SmartCampus.Core.Services;

namespace SmartCampus.Api.Extensions;

public static class ApplicationServicesExtensions
{
    public static IServiceCollection AddApplicationServices(this IServiceCollection services)
    {
        // Fuseau horaire du campus (par défaut Casablanca), configurable avec « Campus:TimeZone ».
        services.AddSingleton(sp =>
            ResolveTimeZone(sp.GetRequiredService<IConfiguration>()["Campus:TimeZone"]));

        services.AddScoped<IBuildingService, BuildingService>();
        services.AddScoped<ISpaceService, SpaceService>();
        services.AddScoped<IReportService, ReportService>();
        services.AddScoped<IOccupancyService, OccupancyService>();
        services.AddScoped<IRecommendationService, RecommendationService>();
        services.AddScoped<IStatisticsService, StatisticsService>();
        services.AddScoped<IUserService, UserService>();
        return services;
    }

    private static TimeZoneInfo ResolveTimeZone(string? configuredId)
    {
        foreach (var id in new[] { configuredId, "Africa/Casablanca", "Morocco Standard Time" })
        {
            if (string.IsNullOrWhiteSpace(id)) continue;
            try
            {
                return TimeZoneInfo.FindSystemTimeZoneById(id);
            }
            catch (Exception ex) when (ex is TimeZoneNotFoundException or InvalidTimeZoneException)
            {
                // on essaie l'identifiant suivant
            }
        }
        return TimeZoneInfo.Utc;
    }
}
