namespace BulkManager.Infrastructure;

public static class BulkManagerDb
{
    public static string DatabasePath { get; } = Path.Combine(
        Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData),
        "BulkManager", "bulkmanager.db");

    public static BulkDbContext CreateContext()
    {
        Directory.CreateDirectory(Path.GetDirectoryName(DatabasePath)!);
        return new BulkDbContext(DatabasePath);
    }

    public static async Task InitializeAsync()
    {
        await using var db = CreateContext();
        await db.Database.EnsureCreatedAsync();
        await DbSeeder.SeedAsync(db);
    }
}
