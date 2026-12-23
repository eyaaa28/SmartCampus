using SmartCampus.Core.Entities;
using SmartCampus.Core.Enums;
using SmartCampus.Core.Interfaces;

namespace SmartCampus.Api.Extensions;

public static class SeedExtensions
{
    /// <summary>
    /// Crée le premier administrateur au démarrage s'il n'existe pas encore,
    /// à partir de la section « SeedAdmin » de appsettings.json.
    /// </summary>
    public static async Task SeedAdminAsync(this WebApplication app)
    {
        var section = app.Configuration.GetSection("SeedAdmin");
        var email = section["Email"];
        var password = section["Password"];

        if (string.IsNullOrWhiteSpace(email) || string.IsNullOrWhiteSpace(password))
            return;

        using var scope = app.Services.CreateScope();
        var users = scope.ServiceProvider.GetRequiredService<IUserRepository>();
        var hasher = scope.ServiceProvider.GetRequiredService<IPasswordHasher>();

        if (await users.GetByEmailAsync(email) is not null)
            return;

        await users.CreateAsync(new User
        {
            FullName = section["FullName"] ?? "Administrateur",
            Email = email,
            PasswordHash = hasher.Hash(password),
            Role = Role.Admin
        });

        app.Logger.LogInformation("Compte administrateur initial créé : {Email}", email);
    }
}
