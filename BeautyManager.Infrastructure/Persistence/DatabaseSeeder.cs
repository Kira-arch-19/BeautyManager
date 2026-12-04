using BeautyManager.Domain.Entities;
using Microsoft.EntityFrameworkCore;

namespace BeautyManager.Infrastructure.Persistence;

public static class DatabaseSeeder
{
    public static async Task SeedAsync(
        ApplicationDbContext context)
    {
        if (!await context.BusinessSettings.AnyAsync())
        {
            var settings = new BusinessSettings(
                "Beauty Manager");

            context.BusinessSettings.Add(settings);

            await context.SaveChangesAsync();
        }
    }
}