using Microsoft.EntityFrameworkCore;
using PRM.Application.Common.Interfaces.Infrastructure;
using PRM.Domain.Entities;
using PRM.Domain.Enums;

namespace PRM.Infrastructure.Persistence.Seeds;

public static class DatabaseSeeder
{
    private const string AdminUsername = "admin";
    private const string AdminDefaultPassword = "Admin@1234";

    public static async Task SeedAsync(AppDbContext context, IPasswordHasher passwordHasher)
    {
        await SeedSystemConfigurationsAsync(context);
        await SeedAdminUserAsync(context, passwordHasher);
    }

    private static async Task SeedAdminUserAsync(AppDbContext context, IPasswordHasher passwordHasher)
    {
        if (await context.Users.AnyAsync(u => u.Username == AdminUsername))
            return;

        var now = DateTime.UtcNow;

        var adminUser = new User
        {
            Username = AdminUsername,
            Email = "admin@prmtool.local",
            FullName = "System Administrator",
            PasswordHash = passwordHasher.Hash(AdminDefaultPassword),
            Role = UserRole.Admin,
            IsActive = true,
            ForcePasswordChange = true,
            CreatedAt = now,
            UpdatedAt = now
        };

        await context.Users.AddAsync(adminUser);
        await context.SaveChangesAsync();
    }

    private static async Task SeedSystemConfigurationsAsync(AppDbContext context)
    {
        var defaults = new Dictionary<string, string>
        {
            { "LLMProvider",       "Gemini" },
            { "LLMApiKey",         "" },
            { "SchedulerInterval", "4" },
            { "MaxWeeklyHours",    "40" }
        };

        var now = DateTime.UtcNow;

        foreach (var (key, value) in defaults)
        {
            if (!await context.SystemConfigurations.AnyAsync(sc => sc.Key == key))
            {
                await context.SystemConfigurations.AddAsync(new SystemConfiguration
                {
                    Key = key,
                    Value = value,
                    UpdatedAt = now
                });
            }
        }

        await context.SaveChangesAsync();
    }
}
