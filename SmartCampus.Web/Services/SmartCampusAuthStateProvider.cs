using System.Security.Claims;
using System.Security.Cryptography;
using System.Text.Json;
using Microsoft.AspNetCore.Components.Authorization;
using Microsoft.AspNetCore.Components.Server.ProtectedBrowserStorage;

namespace SmartCampus.Web.Services;

/// <summary>
/// Garde le jeton JWT dans le stockage de session du navigateur (chiffré)
/// et fournit l'identité de l'utilisateur connecté aux composants Blazor.
/// </summary>
public class SmartCampusAuthStateProvider(ProtectedSessionStorage storage) : AuthenticationStateProvider
{
    private const string StorageKey = "smartcampus.token";
    private static readonly AuthenticationState Anonymous = new(new ClaimsPrincipal(new ClaimsIdentity()));

    private string? _token;
    private bool _loaded;

    public string? Token => _token;

    public async Task EnsureLoadedAsync()
    {
        if (_loaded) return;

        try
        {
            var result = await storage.GetAsync<string>(StorageKey);
            _token = result.Success ? result.Value : null;
            _loaded = true;
        }
        catch (InvalidOperationException)
        {
            // Le navigateur n'est pas encore prêt : on réessaiera plus tard.
        }
        catch (CryptographicException)
        {
            // Ancien jeton illisible (clés de protection renouvelées) : on repart de zéro.
            _token = null;
            _loaded = true;
        }
    }

    public override async Task<AuthenticationState> GetAuthenticationStateAsync()
    {
        await EnsureLoadedAsync();
        return BuildState(_token);
    }

    public async Task SignInAsync(string token)
    {
        _token = token;
        _loaded = true;
        await storage.SetAsync(StorageKey, token);
        NotifyAuthenticationStateChanged(Task.FromResult(BuildState(token)));
    }

    public async Task SignOutAsync()
    {
        _token = null;
        _loaded = true;
        await storage.DeleteAsync(StorageKey);
        NotifyAuthenticationStateChanged(Task.FromResult(Anonymous));
    }

    private static AuthenticationState BuildState(string? token)
    {
        if (string.IsNullOrWhiteSpace(token)) return Anonymous;

        try
        {
            var parts = token.Split('.');
            if (parts.Length < 2) return Anonymous;

            var payload = parts[1].Replace('-', '+').Replace('_', '/');
            payload = payload.PadRight(payload.Length + (4 - payload.Length % 4) % 4, '=');

            using var document = JsonDocument.Parse(Convert.FromBase64String(payload));
            var root = document.RootElement;

            if (root.TryGetProperty("exp", out var exp)
                && exp.TryGetInt64(out var seconds)
                && DateTimeOffset.FromUnixTimeSeconds(seconds) <= DateTimeOffset.UtcNow)
                return Anonymous;

            var claims = new List<Claim>();
            foreach (var property in root.EnumerateObject())
            {
                var type = MapClaimType(property.Name);
                if (property.Value.ValueKind == JsonValueKind.Array)
                {
                    foreach (var item in property.Value.EnumerateArray())
                        claims.Add(new Claim(type, item.ToString()));
                }
                else
                {
                    claims.Add(new Claim(type, property.Value.ToString()));
                }
            }

            var identity = new ClaimsIdentity(claims, "jwt", ClaimTypes.Name, ClaimTypes.Role);
            return new AuthenticationState(new ClaimsPrincipal(identity));
        }
        catch (Exception ex) when (ex is FormatException or JsonException)
        {
            return Anonymous;
        }
    }

    private static string MapClaimType(string name) => name switch
    {
        "role" or "roles" or ClaimTypes.Role => ClaimTypes.Role,
        "name" or "unique_name" or ClaimTypes.Name => ClaimTypes.Name,
        "nameid" or "sub" or ClaimTypes.NameIdentifier => ClaimTypes.NameIdentifier,
        "email" or ClaimTypes.Email => ClaimTypes.Email,
        _ => name
    };
}
