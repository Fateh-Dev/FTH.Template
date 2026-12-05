using Microsoft.EntityFrameworkCore;

namespace TemplateApp.EntityFrameworkCore;

public static class DatabaseMigrationRunner
{
    private const string InitialMigrationId = "20261205000100_InitialSchema";

    public static async Task MigrateAsync(AppDb db, CancellationToken cancellationToken = default)
    {
        if (db.Database.IsSqlite()
            && await HasLegacySchemaAsync(db, cancellationToken)
            && !await HasMigrationHistoryAsync(db, cancellationToken))
        {
            await db.Database.ExecuteSqlRawAsync(
                "CREATE TABLE IF NOT EXISTS __EFMigrationsHistory (MigrationId TEXT NOT NULL CONSTRAINT PK___EFMigrationsHistory PRIMARY KEY, ProductVersion TEXT NOT NULL);",
                cancellationToken);
            await db.Database.ExecuteSqlRawAsync(
                "INSERT INTO __EFMigrationsHistory (MigrationId, ProductVersion) VALUES ({0}, {1});",
                [InitialMigrationId, "10.0.15"], cancellationToken);
        }

        await db.Database.MigrateAsync(cancellationToken);
    }

    private static async Task<bool> HasLegacySchemaAsync(AppDb db, CancellationToken cancellationToken) =>
        await TableExistsAsync(db, "Users", cancellationToken)
        && await TableExistsAsync(db, "Roles", cancellationToken)
        && await TableExistsAsync(db, "RolePermissions", cancellationToken)
        && await TableExistsAsync(db, "Employees", cancellationToken)
        && await TableExistsAsync(db, "LeaveRequests", cancellationToken)
        && await TableExistsAsync(db, "ArchiveEntries", cancellationToken);

    private static async Task<bool> HasMigrationHistoryAsync(AppDb db, CancellationToken cancellationToken) =>
        await TableExistsAsync(db, "__EFMigrationsHistory", cancellationToken);

    private static async Task<bool> TableExistsAsync(AppDb db, string table, CancellationToken cancellationToken)
    {
        await db.Database.OpenConnectionAsync(cancellationToken);
        try
        {
            await using var command = db.Database.GetDbConnection().CreateCommand();
            command.CommandText = "SELECT COUNT(*) FROM sqlite_master WHERE type = 'table' AND name = $name";
            var parameter = command.CreateParameter(); parameter.ParameterName = "$name"; parameter.Value = table;
            command.Parameters.Add(parameter);
            return Convert.ToInt32(await command.ExecuteScalarAsync(cancellationToken)) > 0;
        }
        finally
        {
            await db.Database.CloseConnectionAsync();
        }
    }
}
