using Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore;

namespace Api.IntegrationTests.Shared;

/// <summary>
/// Contains methods to interact with the database of the API that is under test
/// </summary>
public static class DatabaseTestUtility
{
    /// <summary> Recreate the database, removing all data. Is slower than <see cref="ClearAllTablesAsync"/> </summary>
    public static async Task RecreateDatabaseAsync()
    {
        await using var context = CreateContext();
        await context.Database.EnsureDeletedAsync();
        await context.Database.EnsureCreatedAsync();
    }
    
    /// <summary> Deletes all rows of all tables. Can be used to get a clean database state before a test </summary>
    public static async Task ClearAllTablesAsync()
    {
        await using var context = CreateContext();
        context.Links.RemoveRange(context.Links);
        await context.SaveChangesAsync();
    }

    /// <summary> Can be used to access the database (for arranging or asserting in a test) </summary>
    public static AppDbContext CreateContext()
    {
        string dbConnectionString = GetDbConnectionString();

        var contextOptions = new DbContextOptionsBuilder<AppDbContext>()
            .UseSqlite(dbConnectionString)
            .Options;
        return new AppDbContext(contextOptions);
    }

    public static string GetDbConnectionString()
    {
        const string envVariableName = "ConnectionStrings__Database";
        string dbConnectionString = Environment.GetEnvironmentVariable(envVariableName) ?? "Data Source=urls-test.db";
        return dbConnectionString;
    }
}
