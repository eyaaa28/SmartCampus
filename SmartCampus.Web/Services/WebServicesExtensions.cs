using Microsoft.AspNetCore.Components.Authorization;

namespace SmartCampus.Web.Services;

public static class WebServicesExtensions
{
    public static IServiceCollection AddSmartCampusWeb(
        this IServiceCollection services, IConfiguration configuration)
    {
        var apiBaseUrl = configuration["Api:BaseUrl"] ?? "https://localhost:7006";

        services.AddCascadingAuthenticationState();
        services.AddAuthorizationCore();

        services.AddScoped<SmartCampusAuthStateProvider>();
        services.AddScoped<AuthenticationStateProvider>(
            sp => sp.GetRequiredService<SmartCampusAuthStateProvider>());

        services.AddHttpClient<ApiClient>(client => client.BaseAddress = new Uri(apiBaseUrl));

        return services;
    }
}
