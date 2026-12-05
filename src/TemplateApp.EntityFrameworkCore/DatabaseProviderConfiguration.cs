using Microsoft.Data.Sqlite;
using Microsoft.EntityFrameworkCore;

namespace TemplateApp.EntityFrameworkCore;

public static class DatabaseProviderConfiguration
{
    public static bool IsPostgreSql(string connectionString) =>
        connectionString.Split(';', StringSplitOptions.RemoveEmptyEntries)
            .Any(part => part.TrimStart().StartsWith("Host=", StringComparison.OrdinalIgnoreCase));

    public static void Configure(DbContextOptionsBuilder options, string connectionString, string contentRoot)
    {
        if (IsPostgreSql(connectionString))
        {
            options.UseNpgsql(connectionString);
            return;
        }

        var sqlite = new SqliteConnectionStringBuilder(connectionString);
        if (string.IsNullOrWhiteSpace(sqlite.DataSource))
            throw new InvalidOperationException("The SQLite connection string must include a Data Source value.");

        if (!string.Equals(sqlite.DataSource, ":memory:", StringComparison.OrdinalIgnoreCase)
            && !Path.IsPathRooted(sqlite.DataSource))
        {
            var dataDirectory = DatabasePath.Resolve(contentRoot);
            Directory.CreateDirectory(dataDirectory);
            sqlite.DataSource = Path.GetFullPath(sqlite.DataSource, dataDirectory);
        }

        options.UseSqlite(sqlite.ConnectionString);
    }
}
