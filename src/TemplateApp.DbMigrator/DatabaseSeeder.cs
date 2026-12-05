using TemplateApp.Domain.Entities;
using TemplateApp.Domain.Shared;
using TemplateApp.EntityFrameworkCore;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;

namespace TemplateApp.DbMigrator;

public static class DatabaseSeeder
{
    public static async Task SeedAsync(IServiceProvider services, bool isProduction)
{
    using var scope = services.CreateScope();
    var db = scope.ServiceProvider.GetRequiredService<AppDb>();
    var hasher = scope.ServiceProvider.GetRequiredService<IPasswordHasher<AppUser>>();
    if (db.Database.IsSqlite())
    {
        await db.Database.ExecuteSqlRawAsync("CREATE TABLE IF NOT EXISTS LeaveRequests (Id INTEGER NOT NULL CONSTRAINT PK_LeaveRequests PRIMARY KEY AUTOINCREMENT, EmployeeId INTEGER NOT NULL, StartDate TEXT NOT NULL, EndDate TEXT NOT NULL, Reason TEXT NOT NULL, Status TEXT NOT NULL, CreatedAt TEXT NOT NULL, DecisionNote TEXT NULL, CONSTRAINT FK_LeaveRequests_Employees_EmployeeId FOREIGN KEY (EmployeeId) REFERENCES Employees (Id) ON DELETE CASCADE);");
        await db.Database.ExecuteSqlRawAsync("CREATE INDEX IF NOT EXISTS IX_LeaveRequests_EmployeeId ON LeaveRequests (EmployeeId);");
        await db.Database.ExecuteSqlRawAsync("CREATE TABLE IF NOT EXISTS ArchiveEntries (Id TEXT NOT NULL CONSTRAINT PK_ArchiveEntries PRIMARY KEY, Name TEXT NOT NULL, Type TEXT NOT NULL, Size INTEGER NOT NULL, Modified INTEGER NOT NULL, Added INTEGER NOT NULL, Favorite INTEGER NOT NULL, Kind TEXT NOT NULL, Content BLOB NOT NULL);");
    }
    if (!await db.Roles.AnyAsync())
    {
        var admin = new AppRole { Name = "Administrateur", Description = "Accès complet à l’espace de travail." };
        var manager = new AppRole { Name = "Gestionnaire d’espace", Description = "Gestion des accès et de l’archive." };
        var reader = new AppRole { Name = "Consultation", Description = "Consultation des informations autorisées." };
        admin.Permissions.AddRange(PermissionCatalog.All.Select(key => new RolePermission { Key = key }));
        manager.Permissions.AddRange(new[] { "dashboard.view", "archive.view", "archive.create", "archive.edit", "archive.delete", "archive.share", "settings.view", "settings.manage", "users.view", "roles.view" }.Select(key => new RolePermission { Key = key }));
        reader.Permissions.AddRange(new[] { "dashboard.view", "archive.view" }.Select(key => new RolePermission { Key = key }));
        db.Roles.AddRange(admin, manager, reader);
        await db.SaveChangesAsync();
    }
    var adminRole = await db.Roles.Include(r => r.Permissions).SingleOrDefaultAsync(r => r.Name == "Administrateur");
    if (adminRole is not null)
    {
        var known = adminRole.Permissions.Select(p => p.Key).ToHashSet(StringComparer.Ordinal);
        foreach (var permission in PermissionCatalog.All.Where(p => !known.Contains(p))) adminRole.Permissions.Add(new RolePermission { RoleId = adminRole.Id, Key = permission });
        await db.SaveChangesAsync();
    }
    var managerRole = await db.Roles.Include(r => r.Permissions).SingleOrDefaultAsync(r => r.Name == "Gestionnaire d’espace")
        ?? await db.Roles.Include(r => r.Permissions).SingleOrDefaultAsync(r => r.Name == "Gestionnaire RH");
    if (managerRole is not null)
    {
        if (managerRole.Name == "Gestionnaire RH" && !await db.Roles.AnyAsync(role => role.Name == "Gestionnaire d’espace"))
            managerRole.Name = "Gestionnaire d’espace";
        var managerDefaults = new[] { "dashboard.view", "archive.view", "archive.create", "archive.edit", "archive.delete", "archive.share", "settings.view", "settings.manage", "users.view", "roles.view" };
        var known = managerRole.Permissions.Select(p => p.Key).ToHashSet(StringComparer.Ordinal);
        foreach (var permission in managerDefaults.Where(p => !known.Contains(p))) managerRole.Permissions.Add(new RolePermission { RoleId = managerRole.Id, Key = permission });
        await db.SaveChangesAsync();
    }
    var verticalPermissions = await db.RolePermissions
        .Where(permission => permission.Key.StartsWith("employees.") || permission.Key.StartsWith("leaves.") || permission.Key.StartsWith("reports."))
        .ToListAsync();
    if (verticalPermissions.Count > 0)
    {
        db.RolePermissions.RemoveRange(verticalPermissions);
        await db.SaveChangesAsync();
    }
    var readerRole = await db.Roles.Include(r => r.Permissions).SingleOrDefaultAsync(r => r.Name == "Consultation");
    if (readerRole is not null)
    {
        var known = readerRole.Permissions.Select(permission => permission.Key).ToHashSet(StringComparer.Ordinal);
        foreach (var permission in new[] { "dashboard.view", "archive.view" }.Where(permission => !known.Contains(permission)))
            readerRole.Permissions.Add(new RolePermission { RoleId = readerRole.Id, Key = permission });
        if (readerRole.Permissions.Count > known.Count) await db.SaveChangesAsync();
    }
    if (!await db.Users.AnyAsync())
    {
        var role = await db.Roles.SingleAsync(r => r.Name == "Administrateur");
        var password = Environment.GetEnvironmentVariable("TEMPLATE_ADMIN_PASSWORD") ?? Environment.GetEnvironmentVariable("GRH_ADMIN_PASSWORD");
        if (string.IsNullOrWhiteSpace(password))
        {
            if (isProduction) throw new InvalidOperationException("Set TEMPLATE_ADMIN_PASSWORD before starting the API in Production.");
            password = "ChangeMe123!";
        }
        var user = new AppUser { Name = Environment.GetEnvironmentVariable("TEMPLATE_ADMIN_NAME") ?? "Template Administrator", Email = Environment.GetEnvironmentVariable("TEMPLATE_ADMIN_EMAIL") ?? Environment.GetEnvironmentVariable("GRH_ADMIN_EMAIL") ?? "admin@template-app.local", RoleId = role.Id, IsActive = true };
        user.PasswordHash = hasher.HashPassword(user, password);
        db.Users.Add(user);
        await db.SaveChangesAsync();
    }
}
}
