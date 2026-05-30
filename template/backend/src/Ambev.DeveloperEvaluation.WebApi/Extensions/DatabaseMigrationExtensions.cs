using Ambev.DeveloperEvaluation.ORM;
using Microsoft.EntityFrameworkCore;

namespace Ambev.DeveloperEvaluation.WebApi.Extensions;

public static class DatabaseMigrationExtensions
{
    private static readonly TimeSpan MigrationTimeout = TimeSpan.FromSeconds(30);

    public static async Task ApplyDatabaseMigrationsAsync(this WebApplication app)
    {
        var databaseProvider = app.Configuration["Database:Provider"] ?? "PostgreSql";

        if (!databaseProvider.Equals("PostgreSql", StringComparison.OrdinalIgnoreCase))
        {
            app.Logger.LogInformation("Skipping EF migrations because database provider is {DatabaseProvider}.", databaseProvider);
            return;
        }

        await using var scope = app.Services.CreateAsyncScope();
        var context = scope.ServiceProvider.GetRequiredService<DefaultContext>();

        using var timeout = new CancellationTokenSource(MigrationTimeout);
        var pendingMigrations = (await context.Database.GetPendingMigrationsAsync(timeout.Token)).ToList();

        if (pendingMigrations.Count == 0)
        {
            app.Logger.LogInformation("Database is already up to date. No EF migrations were applied.");
            return;
        }

        app.Logger.LogInformation(
            "Applying {MigrationCount} pending EF migration(s): {Migrations}",
            pendingMigrations.Count,
            string.Join(", ", pendingMigrations));

        await context.Database.MigrateAsync(timeout.Token);

        app.Logger.LogInformation("EF database migrations applied successfully.");
    }
}
