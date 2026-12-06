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
        var managerDefaults = new[] { "dashboard.view", "vehicles.view", "vehicles.create", "vehicles.edit", "clients.view", "clients.create", "clients.edit", "contracts.view", "contracts.create", "contracts.edit", "contracts.return", "fleet.view", "fleet.manage", "reports.view", "archive.view", "archive.create", "archive.edit", "archive.delete", "archive.share", "settings.view", "settings.manage", "users.view", "roles.view" };
        var known = managerRole.Permissions.Select(p => p.Key).ToHashSet(StringComparer.Ordinal);
        foreach (var permission in managerDefaults.Where(p => !known.Contains(p))) managerRole.Permissions.Add(new RolePermission { RoleId = managerRole.Id, Key = permission });
        await db.SaveChangesAsync();
    }
    var verticalPermissions = await db.RolePermissions
        .Where(permission => permission.Key.StartsWith("employees.") || permission.Key.StartsWith("leaves."))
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
        var user = new AppUser { Name = Environment.GetEnvironmentVariable("TEMPLATE_ADMIN_NAME") ?? "Parc Auto Administrator", Email = Environment.GetEnvironmentVariable("TEMPLATE_ADMIN_EMAIL") ?? Environment.GetEnvironmentVariable("GRH_ADMIN_EMAIL") ?? "admin@template-app.local", RoleId = role.Id, IsActive = true };
        user.PasswordHash = hasher.HashPassword(user, password);
        db.Users.Add(user);
        await db.SaveChangesAsync();
    }

    // Seed the reference dataset only when its stable registration/email keys are missing.
    // Never delete or replace records created by users after the first migration.
    var now = DateTimeOffset.UtcNow;
    var demoVehicles = new[]
    {
        DemoVehicle("001234-116-16", "Livan", "X3 Pro", "SUV", "Petrol", "Automatic", "White", 5, 6_500m, 3_800_000m),
        DemoVehicle("001235-116-16", "Livan", "X3 Pro", "SUV", "Petrol", "Automatic", "Black", 5, 6_500m, 3_800_000m),
        DemoVehicle("001236-116-16", "Livan", "X3 Pro", "SUV", "Petrol", "Automatic", "Silver", 5, 6_500m, 3_800_000m),
        DemoVehicle("001237-116-16", "Livan", "X3 Pro", "SUV", "Petrol", "Automatic", "Blue", 5, 6_500m, 3_800_000m),
        DemoVehicle("001238-116-16", "Volkswagen", "Tharu", "SUV", "Petrol", "Automatic", "White", 5, 10_000m, 5_200_000m),
        DemoVehicle("001239-116-16", "Volkswagen", "Tharu", "SUV", "Petrol", "Automatic", "Grey", 5, 10_000m, 5_200_000m),
        DemoVehicle("001240-116-16", "Volkswagen", "Tharu", "SUV", "Petrol", "Automatic", "Black", 5, 10_000m, 5_200_000m),
        DemoVehicle("001241-116-16", "Volkswagen", "Tharu", "SUV", "Petrol", "Automatic", "Red", 5, 10_000m, 5_200_000m),
        DemoVehicle("001242-116-16", "Fiat", "Doblo Vitré", "Utility", "Diesel", "Manual", "White", 5, 8_000m, 4_000_000m)
    };
    var registrationSet = (await db.Vehicles.Select(vehicle => vehicle.Registration).ToListAsync())
        .ToHashSet(StringComparer.OrdinalIgnoreCase);
    var vehiclesToAdd = demoVehicles.Where(vehicle => registrationSet.Add(vehicle.Registration)).ToArray();
    if (vehiclesToAdd.Length > 0)
    {
        db.Vehicles.AddRange(vehiclesToAdd);
        await db.SaveChangesAsync();
    }

    var today = DateOnly.FromDateTime(DateTime.UtcNow);
    var demoClients = new[]
    {
        DemoClient("Yacine Benmansour", "yacine.benmansour@example.test", "+213555010101", "DZ-DEMO-1001", "DZ-LIC-1001", today.AddYears(2)),
        DemoClient("Amira Belkacem", "amira.belkacem@example.test", "+213555010102", "DZ-DEMO-1002", "DZ-LIC-1002", today.AddDays(-30)),
        DemoClient("Fatima Zohra Khelifi", "fatima.khelifi@example.test", "+213555010103", "DZ-DEMO-1003", "DZ-LIC-1003", today.AddDays(14)),
        DemoClient("Sofiane Madani", "sofiane.madani@example.test", "+213555010104", "DZ-DEMO-1004", "DZ-LIC-1004", today.AddYears(5))
    };
    var emailSet = (await db.RentalClients.Select(client => client.Email).ToListAsync())
        .ToHashSet(StringComparer.OrdinalIgnoreCase);
    var clientsToAdd = demoClients.Where(client => emailSet.Add(client.Email)).ToArray();
    if (clientsToAdd.Length > 0)
    {
        db.RentalClients.AddRange(clientsToAdd);
        await db.SaveChangesAsync();
    }
    Console.WriteLine($"Rental demo data: added {vehiclesToAdd.Length} vehicles and {clientsToAdd.Length} clients; no contracts or fleet history were created.");

    Vehicle DemoVehicle(string registration, string make, string model, string category, string fuel, string transmission, string color, int seats, decimal dailyRate, decimal purchasePrice) => new()
    {
        Registration = registration,
        Make = make,
        Model = model,
        Year = 2024,
        Category = category,
        Fuel = fuel,
        Transmission = transmission,
        Color = color,
        Seats = seats,
        DailyRate = dailyRate,
        PurchasePrice = purchasePrice,
        Mileage = 0,
        Status = "available",
        CreatedAt = now,
        UpdatedAt = now
    };

    RentalClient DemoClient(string name, string email, string phone, string nationalId, string license, DateOnly expiresOn) => new()
    {
        Name = name,
        Email = email,
        Phone = phone,
        Address = "Alger, Algérie",
        NationalId = nationalId,
        DriverLicenseNumber = license,
        DriverLicenseExpiresOn = expiresOn,
        Notes = "Compte de démonstration",
        CreatedAt = now
    };
}
}
