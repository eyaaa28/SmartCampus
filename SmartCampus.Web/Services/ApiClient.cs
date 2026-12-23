using System.Globalization;
using System.Net;
using System.Net.Http.Headers;
using System.Net.Http.Json;
using System.Text.Json;
using System.Text.Json.Serialization;
using SmartCampus.Core.DTOs;
using SmartCampus.Core.Enums;

namespace SmartCampus.Web.Services;

/// <summary>Toutes les requêtes vers l'API SmartCampus.</summary>
public class ApiClient(HttpClient http, SmartCampusAuthStateProvider auth)
{
    private static readonly JsonSerializerOptions Json = new(JsonSerializerDefaults.Web)
    {
        Converters = { new JsonStringEnumConverter() }
    };

    public async Task<bool> IsSignedInAsync()
    {
        await auth.EnsureLoadedAsync();
        return auth.Token is not null;
    }

    // ---------- Authentification ----------

    public Task<AuthResponse> LoginAsync(LoginRequest request)
        => SendAsync<AuthResponse>(HttpMethod.Post, "api/auth/login", request, authenticated: false);

    public Task<AuthResponse> RegisterAsync(RegisterRequest request)
        => SendAsync<AuthResponse>(HttpMethod.Post, "api/auth/register", request, authenticated: false);

    // ---------- Bâtiments et espaces ----------

    public Task<List<BuildingDto>> GetBuildingsAsync(bool includeInactive = false)
        => SendAsync<List<BuildingDto>>(HttpMethod.Get,
            Query("api/buildings", ("includeInactive", includeInactive ? "true" : null)));

    public Task<List<SpaceDto>> SearchSpacesAsync(SpaceFilter filter)
        => SendAsync<List<SpaceDto>>(HttpMethod.Get, Query("api/spaces",
            ("buildingId", filter.BuildingId),
            ("type", filter.Type),
            ("status", filter.Status),
            ("floor", filter.Floor),
            ("minCapacity", filter.MinCapacity),
            ("text", filter.Text),
            ("page", filter.Page),
            ("pageSize", filter.PageSize)));

    public Task<SpaceDto> GetSpaceAsync(string spaceId)
        => SendAsync<SpaceDto>(HttpMethod.Get, $"api/spaces/{spaceId}");

    // ---------- Occupation, recommandations, statistiques ----------

    public Task<OccupancyDto> GetCurrentOccupancyAsync(string spaceId)
        => SendAsync<OccupancyDto>(HttpMethod.Get, $"api/spaces/{spaceId}/occupancy/current");

    public Task<List<OccupancyDto>> GetOccupancyHistoryAsync(string spaceId, int limit = 50)
        => SendAsync<List<OccupancyDto>>(HttpMethod.Get,
            Query($"api/spaces/{spaceId}/occupancy/history", ("limit", limit)));

    public Task<OccupancyDto> RecordManualOccupancyAsync(string spaceId, int count)
        => SendAsync<OccupancyDto>(HttpMethod.Post, $"api/spaces/{spaceId}/occupancy",
            new ManualOccupancyRequest { OccupancyCount = count });

    public Task<RecommendationDto> GetRecommendationsAsync(
        string spaceId, int days = 28, int minObservations = 3, int limit = 5)
        => SendAsync<RecommendationDto>(HttpMethod.Get, Query($"api/spaces/{spaceId}/recommendations",
            ("days", days), ("minObservations", minObservations), ("limit", limit)));

    public Task<StatisticsDto> GetStatisticsAsync(int days = 7, string? buildingId = null)
        => SendAsync<StatisticsDto>(HttpMethod.Get,
            Query("api/statistics/occupancy", ("days", days), ("buildingId", buildingId)));

    // ---------- Signalements ----------

    public Task<CrowdReportDto> CreateReportAsync(CrowdReportRequest request)
        => SendAsync<CrowdReportDto>(HttpMethod.Post, "api/reports", request);

    public Task<List<CrowdReportDto>> GetMyReportsAsync(ReportFilter filter)
        => SendAsync<List<CrowdReportDto>>(HttpMethod.Get, Query("api/reports/mine",
            ("status", filter.Status), ("spaceId", filter.SpaceId),
            ("page", filter.Page), ("pageSize", filter.PageSize)));

    public Task<List<CrowdReportDto>> GetReportsAsync(ReportFilter filter)
        => SendAsync<List<CrowdReportDto>>(HttpMethod.Get, Query("api/reports",
            ("status", filter.Status), ("spaceId", filter.SpaceId),
            ("page", filter.Page), ("pageSize", filter.PageSize)));

    public Task<CrowdReportDto> AcceptReportAsync(string reportId)
        => SendAsync<CrowdReportDto>(HttpMethod.Post, $"api/reports/{reportId}/accept");

    public Task<CrowdReportDto> RejectReportAsync(string reportId, string note)
        => SendAsync<CrowdReportDto>(HttpMethod.Post, $"api/reports/{reportId}/reject",
            new ReviewRequest { Note = note });

    // ---------- Comptes (administrateur) ----------

    public Task<List<UserAdminDto>> GetUsersAsync()
        => SendAsync<List<UserAdminDto>>(HttpMethod.Get, "api/users");

    public Task<UserAdminDto> UpdateUserRoleAsync(string userId, Role role)
        => SendAsync<UserAdminDto>(HttpMethod.Put, $"api/users/{userId}/role",
            new UpdateRoleRequest { Role = role });

    public Task<UserAdminDto> SetUserActiveAsync(string userId, bool isActive)
        => SendAsync<UserAdminDto>(HttpMethod.Put, $"api/users/{userId}/status",
            new UpdateStatusRequest { IsActive = isActive });

    // ---------- Mécanique interne ----------

    private async Task<T> SendAsync<T>(
        HttpMethod method, string url, object? body = null, bool authenticated = true)
    {
        await auth.EnsureLoadedAsync();

        using var request = new HttpRequestMessage(method, url);
        if (body is not null)
            request.Content = JsonContent.Create(body, body.GetType(), options: Json);

        if (authenticated && auth.Token is { } token)
            request.Headers.Authorization = new AuthenticationHeaderValue("Bearer", token);

        using var response = await http.SendAsync(request);

        if (!response.IsSuccessStatusCode)
            throw await ToExceptionAsync(response);

        var result = await response.Content.ReadFromJsonAsync<T>(Json);
        return result ?? throw new ApiException(response.StatusCode, "Réponse vide de l'API.");
    }

    private static string Query(string path, params (string Key, object? Value)[] parameters)
    {
        var parts = parameters
            .Select(p => (p.Key, Text: Convert.ToString(p.Value, CultureInfo.InvariantCulture)))
            .Where(p => !string.IsNullOrWhiteSpace(p.Text))
            .Select(p => $"{p.Key}={Uri.EscapeDataString(p.Text!)}");

        var query = string.Join("&", parts);
        return query.Length == 0 ? path : $"{path}?{query}";
    }

    private static async Task<ApiException> ToExceptionAsync(HttpResponseMessage response)
    {
        var message = response.StatusCode switch
        {
            HttpStatusCode.Unauthorized => "Votre session a expiré : reconnectez-vous.",
            HttpStatusCode.Forbidden => "Vous n'avez pas le droit d'effectuer cette action.",
            _ => $"Une erreur est survenue ({(int)response.StatusCode})."
        };

        try
        {
            var text = await response.Content.ReadAsStringAsync();
            if (!string.IsNullOrWhiteSpace(text))
            {
                using var document = JsonDocument.Parse(text);
                var root = document.RootElement;

                if (root.TryGetProperty("errors", out var errors) && errors.ValueKind == JsonValueKind.Object)
                {
                    var messages = errors.EnumerateObject()
                        .SelectMany(p => p.Value.EnumerateArray().Select(e => e.GetString()))
                        .Where(m => !string.IsNullOrWhiteSpace(m));

                    var joined = string.Join(" ", messages);
                    if (joined.Length > 0) message = joined;
                }
                else if (root.TryGetProperty("title", out var title) && title.ValueKind == JsonValueKind.String)
                {
                    message = title.GetString()!;
                }
            }
        }
        catch (JsonException)
        {
            // corps non JSON : on garde le message par défaut
        }

        return new ApiException(response.StatusCode, message);
    }
}
