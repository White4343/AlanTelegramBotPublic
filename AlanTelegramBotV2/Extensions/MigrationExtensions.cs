using AlanTelegramBotV2.Data;
using Microsoft.EntityFrameworkCore;

namespace AlanTelegramBotV2.Extensions;

public static class MigrationExtensions
{
    public static async Task<IApplicationBuilder> UseMigrationAsync(this IApplicationBuilder app)
    {
        using var scope = app!.ApplicationServices.CreateScope();

        await using var dbContext = scope.ServiceProvider.GetRequiredService<ApplicationDbContext>();

        await dbContext.Database.MigrateAsync().ConfigureAwait(false);

        return app;
    }
}