using System.Security.Claims;
using System.Security.Cryptography;
using System.Text;
using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Authentication.Cookies;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;

var builder = WebApplication.CreateBuilder(args);
builder.Logging.ClearProviders();
builder.Logging.AddConsole();
var dataDirectory = Path.Combine(builder.Environment.ContentRootPath, "App_Data");
Directory.CreateDirectory(dataDirectory);
builder.Services.AddDbContext<AppDb>(options => options.UseSqlite($"Data Source={Path.Combine(dataDirectory, "grh-admin.db")}"));
builder.Services.AddScoped<IPasswordHasher<AppUser>, PasswordHasher<AppUser>>();
builder.Services.AddAuthentication(CookieAuthenticationDefaults.AuthenticationScheme).AddCookie(options =>
{
    options.Cookie.Name = "grh.auth";
    options.Cookie.HttpOnly = true;
    options.Cookie.SameSite = SameSiteMode.Lax;
    options.Cookie.SecurePolicy = builder.Environment.IsDevelopment() ? CookieSecurePolicy.SameAsRequest : CookieSecurePolicy.Always;
    options.SlidingExpiration = true;
    options.ExpireTimeSpan = TimeSpan.FromHours(10);
    options.Events.OnRedirectToLogin = context => { context.Response.StatusCode = 401; return Task.CompletedTask; };
    options.Events.OnRedirectToAccessDenied = context => { context.Response.StatusCode = 403; return Task.CompletedTask; };
});
builder.Services.AddAuthorization();
builder.Services.AddCors(options => options.AddPolicy("frontend", policy => policy.WithOrigins("http://localhost:3000", "http://127.0.0.1:3000").AllowAnyHeader().AllowAnyMethod().AllowCredentials()));

var app = builder.Build();
app.UseCors("frontend");
app.UseAuthentication();
app.UseAuthorization();
await SeedDatabase(app);

app.MapGet("/api/health", () => Results.Ok(new { status = "ok", database = "sqlite" }));
app.MapGet("/api/dashboard/summary", async (HttpContext http, AppDb db) =>
{
    if (!await HasPermission(http, db, "dashboard.view")) return Results.Forbid();
    var employees = await db.Employees.AsNoTracking().ToListAsync();
    var requests = await db.LeaveRequests.AsNoTracking().ToListAsync();
    return Results.Ok(new { totalEmployees = employees.Count, activeEmployees = employees.Count(e => e.Status == "active"), employeesOnLeave = employees.Count(e => e.Status == "leave"), pendingLeaveRequests = requests.Count(r => r.Status == "pending") });
}).RequireAuthorization();
app.MapPost("/api/auth/login", async (LoginRequest input, AppDb db, IPasswordHasher<AppUser> hasher, HttpContext http) =>
{
    var email = input.Email.Trim().ToLowerInvariant();
    var user = await db.Users.Include(u => u.Role).ThenInclude(r => r!.Permissions).SingleOrDefaultAsync(u => u.Email == email && u.IsActive);
    if (user is null || hasher.VerifyHashedPassword(user, user.PasswordHash, input.Password) == PasswordVerificationResult.Failed)
        return Results.Problem("Adresse e-mail ou mot de passe incorrect.", statusCode: 401);
    await SignIn(http, user);
    return Results.Ok(ToUser(user));
});
app.MapPost("/api/auth/logout", async (HttpContext http) => { await http.SignOutAsync(); return Results.NoContent(); }).RequireAuthorization();
app.MapGet("/api/auth/me", async (HttpContext http, AppDb db) =>
{
    var user = await CurrentUser(http, db);
    return user is null ? Results.Unauthorized() : Results.Ok(ToUser(user));
});
app.MapPut("/api/profile", async (ProfileRequest input, HttpContext http, AppDb db) =>
{
    var user = await CurrentUser(http, db);
    if (user is null) return Results.Unauthorized();
    if (string.IsNullOrWhiteSpace(input.Name) || string.IsNullOrWhiteSpace(input.Email)) return Results.BadRequest(new { error = "Le nom et l’adresse e-mail sont obligatoires." });
    var email = input.Email.Trim().ToLowerInvariant();
    if (await db.Users.AnyAsync(u => u.Email == email && u.Id != user.Id)) return Results.Conflict(new { error = "Cette adresse e-mail est déjà utilisée." });
    user.Name = input.Name.Trim(); user.Email = email; user.Phone = input.Phone?.Trim();
    await db.SaveChangesAsync();
    await SignIn(http, user);
    return Results.Ok(ToUser(user));
}).RequireAuthorization();
app.MapPost("/api/profile/password", async (PasswordRequest input, HttpContext http, AppDb db, IPasswordHasher<AppUser> hasher) =>
{
    var user = await CurrentUser(http, db);
    if (user is null) return Results.Unauthorized();
    if (hasher.VerifyHashedPassword(user, user.PasswordHash, input.CurrentPassword) == PasswordVerificationResult.Failed) return Results.BadRequest(new { error = "Le mot de passe actuel est incorrect." });
    if (input.NewPassword.Length < 8) return Results.BadRequest(new { error = "Le nouveau mot de passe doit contenir au moins 8 caractères." });
    user.PasswordHash = hasher.HashPassword(user, input.NewPassword);
    await db.SaveChangesAsync();
    return Results.NoContent();
}).RequireAuthorization();

app.MapGet("/api/employees", async (HttpContext http, AppDb db, string? q, string? status) =>
{
    if (!await HasPermission(http, db, "employees.view")) return Results.Forbid();
    var query = db.Employees.AsNoTracking().AsQueryable();
    if (!string.IsNullOrWhiteSpace(q)) query = query.Where(e => e.Name.Contains(q) || e.Title.Contains(q) || e.Department.Contains(q));
    if (!string.IsNullOrWhiteSpace(status) && status != "all") query = query.Where(e => e.Status == status);
    return Results.Ok(await query.OrderBy(e => e.Name).Select(e => new EmployeeDto(e.Id, e.Name, e.Title, e.Department, e.Contract, e.Status, e.UpdatedAt)).ToListAsync());
}).RequireAuthorization();
app.MapPost("/api/employees", async (EmployeeInput input, HttpContext http, AppDb db) =>
{
    if (!await HasPermission(http, db, "employees.create")) return Results.Forbid();
    if (string.IsNullOrWhiteSpace(input.Name) || string.IsNullOrWhiteSpace(input.Title)) return Results.BadRequest(new { error = "Le nom et le poste sont obligatoires." });
    var entity = new Employee { Name = input.Name.Trim(), Title = input.Title.Trim(), Department = input.Department.Trim(), Contract = input.Contract.Trim(), Status = input.Status, UpdatedAt = DateTimeOffset.UtcNow };
    db.Employees.Add(entity); await db.SaveChangesAsync();
    return Results.Created($"/api/employees/{entity.Id}", ToEmployee(entity));
}).RequireAuthorization();
app.MapPut("/api/employees/{id:int}", async (int id, EmployeeInput input, HttpContext http, AppDb db) =>
{
    if (!await HasPermission(http, db, "employees.edit")) return Results.Forbid();
    var entity = await db.Employees.FindAsync(id); if (entity is null) return Results.NotFound();
    entity.Name = input.Name.Trim(); entity.Title = input.Title.Trim(); entity.Department = input.Department.Trim(); entity.Contract = input.Contract.Trim(); entity.Status = input.Status; entity.UpdatedAt = DateTimeOffset.UtcNow;
    await db.SaveChangesAsync(); return Results.Ok(ToEmployee(entity));
}).RequireAuthorization();
app.MapDelete("/api/employees/{id:int}", async (int id, HttpContext http, AppDb db) =>
{
    if (!await HasPermission(http, db, "employees.delete")) return Results.Forbid();
    var entity = await db.Employees.FindAsync(id); if (entity is null) return Results.NotFound();
    db.Employees.Remove(entity); await db.SaveChangesAsync(); return Results.NoContent();
}).RequireAuthorization();

app.MapGet("/api/leaves", async (HttpContext http, AppDb db) =>
{
    if (!await HasPermission(http, db, "leaves.view")) return Results.Forbid();
    return Results.Ok(await db.LeaveRequests.AsNoTracking().Include(r => r.Employee).OrderByDescending(r => r.StartDate).Select(r => new LeaveDto(r.Id, r.EmployeeId, r.Employee!.Name, r.StartDate, r.EndDate, r.Reason, r.Status, r.CreatedAt)).ToListAsync());
}).RequireAuthorization();
app.MapPost("/api/leaves", async (LeaveInput input, HttpContext http, AppDb db) =>
{
    if (!await HasPermission(http, db, "leaves.create")) return Results.Forbid();
    if (string.IsNullOrWhiteSpace(input.Reason) || !DateOnly.TryParse(input.StartDate, out var start) || !DateOnly.TryParse(input.EndDate, out var end) || end < start) return Results.BadRequest(new { error = "Vérifiez le motif et les dates de la demande." });
    if (!await db.Employees.AnyAsync(e => e.Id == input.EmployeeId)) return Results.BadRequest(new { error = "L’employé sélectionné est introuvable." });
    var request = new LeaveRequest { EmployeeId = input.EmployeeId, StartDate = start.ToString("yyyy-MM-dd"), EndDate = end.ToString("yyyy-MM-dd"), Reason = input.Reason.Trim(), Status = "pending", CreatedAt = DateTimeOffset.UtcNow };
    db.LeaveRequests.Add(request); await db.SaveChangesAsync();
    var employeeName = await db.Employees.Where(e => e.Id == request.EmployeeId).Select(e => e.Name).SingleAsync();
    return Results.Created($"/api/leaves/{request.Id}", new LeaveDto(request.Id, request.EmployeeId, employeeName, request.StartDate, request.EndDate, request.Reason, request.Status, request.CreatedAt));
}).RequireAuthorization();
app.MapPut("/api/leaves/{id:int}/decision", async (int id, LeaveDecision input, HttpContext http, AppDb db) =>
{
    if (input.Status is not ("approved" or "rejected")) return Results.BadRequest(new { error = "Décision invalide." });
    if (!await HasPermission(http, db, $"leaves.{(input.Status == "approved" ? "approve" : "reject")}")) return Results.Forbid();
    var request = await db.LeaveRequests.Include(r => r.Employee).SingleOrDefaultAsync(r => r.Id == id);
    if (request is null) return Results.NotFound();
    if (request.Status != "pending") return Results.Conflict(new { error = "Cette demande a déjà été traitée." });
    request.Status = input.Status; request.DecisionNote = input.Note?.Trim(); await db.SaveChangesAsync();
    return Results.Ok(new LeaveDto(request.Id, request.EmployeeId, request.Employee!.Name, request.StartDate, request.EndDate, request.Reason, request.Status, request.CreatedAt));
}).RequireAuthorization();
app.MapGet("/api/reports/hr-summary", async (HttpContext http, AppDb db) =>
{
    if (!await HasPermission(http, db, "reports.view")) return Results.Forbid();
    var employees = await db.Employees.AsNoTracking().ToListAsync();
    var leaveRequests = await db.LeaveRequests.AsNoTracking().ToListAsync();
    var departments = employees.GroupBy(e => e.Department).OrderBy(g => g.Key).Select(g => new { department = g.Key, total = g.Count(), active = g.Count(e => e.Status == "active") }).ToArray();
    return Results.Ok(new { generatedAt = DateTimeOffset.UtcNow, totalEmployees = employees.Count, activeEmployees = employees.Count(e => e.Status == "active"), inactiveEmployees = employees.Count(e => e.Status == "inactive"), employeesOnLeave = employees.Count(e => e.Status == "leave"), pendingLeaveRequests = leaveRequests.Count(r => r.Status == "pending"), approvedLeaveRequests = leaveRequests.Count(r => r.Status == "approved"), departments });
}).RequireAuthorization();

app.MapGet("/api/archive", async (HttpContext http, AppDb db) =>
{
    if (!await HasPermission(http, db, "archive.view")) return Results.Forbid();
    var files = await db.ArchiveEntries.AsNoTracking().OrderByDescending(e => e.Added).ToListAsync();
    return Results.Ok(files.Select(ArchiveMapping.ToArchive));
}).RequireAuthorization();
app.MapPost("/api/archive", async (ArchiveInput input, HttpContext http, AppDb db) =>
{
    if (!await HasPermission(http, db, "archive.create")) return Results.Forbid();
    if (string.IsNullOrWhiteSpace(input.Name) || input.Name.Length > 255 || input.Kind is not ("file" or "folder")) return Results.BadRequest(new { error = "Le nom ou le type de l’élément est invalide." });
    byte[] content;
    try { content = string.IsNullOrEmpty(input.ContentBase64) ? [] : Convert.FromBase64String(input.ContentBase64); }
    catch (FormatException) { return Results.BadRequest(new { error = "Le contenu du fichier est invalide." }); }
    if (content.Length > 15 * 1024 * 1024) return Results.BadRequest(new { error = "Chaque fichier doit faire 15 Mo maximum." });
    if (input.Kind == "folder" && content.Length > 0) return Results.BadRequest(new { error = "Un dossier ne peut pas contenir de données de fichier." });
    var entry = new ArchiveEntry { Id = string.IsNullOrWhiteSpace(input.Id) ? Guid.NewGuid().ToString("N") : input.Id, Name = input.Name.Trim(), Type = input.Kind == "folder" ? "folder" : (input.Type ?? "application/octet-stream"), Size = content.Length, Modified = input.Modified, Added = input.Added == 0 ? DateTimeOffset.UtcNow.ToUnixTimeMilliseconds() : input.Added, Favorite = input.Favorite, Kind = input.Kind, Content = content };
    db.ArchiveEntries.Add(entry); await db.SaveChangesAsync();
    return Results.Created($"/api/archive/{entry.Id}", ArchiveMapping.ToArchive(entry));
}).RequireAuthorization();
app.MapPut("/api/archive/{id}", async (string id, ArchiveUpdate input, HttpContext http, AppDb db) =>
{
    if (!await HasPermission(http, db, "archive.edit")) return Results.Forbid();
    var entry = await db.ArchiveEntries.FindAsync(id); if (entry is null) return Results.NotFound();
    if (string.IsNullOrWhiteSpace(input.Name) || input.Name.Length > 255) return Results.BadRequest(new { error = "Le nom de l’élément est invalide." });
    entry.Name = input.Name.Trim(); entry.Favorite = input.Favorite; await db.SaveChangesAsync(); return Results.Ok(ArchiveMapping.ToArchive(entry));
}).RequireAuthorization();
app.MapDelete("/api/archive/{id}", async (string id, HttpContext http, AppDb db) =>
{
    if (!await HasPermission(http, db, "archive.delete")) return Results.Forbid();
    var entry = await db.ArchiveEntries.FindAsync(id); if (entry is null) return Results.NotFound();
    db.ArchiveEntries.Remove(entry); await db.SaveChangesAsync(); return Results.NoContent();
}).RequireAuthorization();

app.MapGet("/api/roles", async (HttpContext http, AppDb db) =>
{
    if (!await HasPermission(http, db, "roles.view")) return Results.Forbid();
    return Results.Ok(await db.Roles.AsNoTracking().Include(r => r.Permissions).Select(r => new RoleDto(r.Id, r.Name, r.Description, r.Permissions.Select(p => p.Key).ToArray())).ToListAsync());
}).RequireAuthorization();
app.MapPost("/api/roles", async (RoleInput input, HttpContext http, AppDb db) =>
{
    if (!await HasPermission(http, db, "roles.manage")) return Results.Forbid();
    if (string.IsNullOrWhiteSpace(input.Name)) return Results.BadRequest(new { error = "Le nom du rôle est obligatoire." });
    var role = new AppRole { Name = input.Name.Trim(), Description = input.Description?.Trim() ?? "" };
    db.Roles.Add(role); await db.SaveChangesAsync(); return Results.Created($"/api/roles/{role.Id}", new RoleDto(role.Id, role.Name, role.Description, []));
}).RequireAuthorization();
app.MapPut("/api/roles/{id:int}", async (int id, RoleInput input, HttpContext http, AppDb db) =>
{
    if (!await HasPermission(http, db, "roles.manage")) return Results.Forbid();
    var role = await db.Roles.FindAsync(id); if (role is null) return Results.NotFound();
    if (string.IsNullOrWhiteSpace(input.Name)) return Results.BadRequest(new { error = "Le nom du rôle est obligatoire." });
    role.Name = input.Name.Trim(); role.Description = input.Description?.Trim() ?? ""; await db.SaveChangesAsync(); return Results.Ok(new RoleDto(role.Id, role.Name, role.Description, []));
}).RequireAuthorization();
app.MapPut("/api/roles/{id:int}/permissions", async (int id, PermissionUpdate input, HttpContext http, AppDb db) =>
{
    if (!await HasPermission(http, db, "roles.manage")) return Results.Forbid();
    var role = await db.Roles.Include(r => r.Permissions).SingleOrDefaultAsync(r => r.Id == id); if (role is null) return Results.NotFound();
    var desired = input.Permissions.Where(PermissionCatalog.All.Contains).ToHashSet(StringComparer.Ordinal);
    db.RolePermissions.RemoveRange(role.Permissions.Where(permission => !desired.Contains(permission.Key)));
    var existing = role.Permissions.Select(permission => permission.Key).ToHashSet(StringComparer.Ordinal);
    foreach (var key in desired.Except(existing)) role.Permissions.Add(new RolePermission { RoleId = id, Key = key });
    await db.SaveChangesAsync(); return Results.Ok(new RoleDto(role.Id, role.Name, role.Description, desired.ToArray()));
}).RequireAuthorization();
app.MapGet("/api/users", async (HttpContext http, AppDb db) =>
{
    if (!await HasPermission(http, db, "users.view")) return Results.Forbid();
    return Results.Ok(await db.Users.AsNoTracking().Include(u => u.Role).Select(u => new { u.Id, u.Name, u.Email, Role = u.Role!.Name, RoleId = u.RoleId, u.IsActive }).ToListAsync());
}).RequireAuthorization();
app.MapPost("/api/users", async (UserInput input, HttpContext http, AppDb db, IPasswordHasher<AppUser> hasher) =>
{
    if (!await HasPermission(http, db, "users.create")) return Results.Forbid();
    var email = input.Email.Trim().ToLowerInvariant();
    if (string.IsNullOrWhiteSpace(input.Name) || input.Password.Length < 8) return Results.BadRequest(new { error = "Un nom et un mot de passe d’au moins 8 caractères sont requis." });
    if (await db.Users.AnyAsync(u => u.Email == email)) return Results.Conflict(new { error = "Cette adresse e-mail est déjà utilisée." });
    if (!await db.Roles.AnyAsync(r => r.Id == input.RoleId)) return Results.BadRequest(new { error = "Le rôle sélectionné est invalide." });
    var user = new AppUser { Name = input.Name.Trim(), Email = email, RoleId = input.RoleId, IsActive = true };
    user.PasswordHash = hasher.HashPassword(user, input.Password); db.Users.Add(user); await db.SaveChangesAsync();
    return Results.Created($"/api/users/{user.Id}", new { user.Id, user.Name, user.Email, user.RoleId, user.IsActive });
}).RequireAuthorization();

app.Run();

static async Task<bool> HasPermission(HttpContext http, AppDb db, string permission)
{
    var id = http.User.FindFirstValue(ClaimTypes.NameIdentifier);
    return int.TryParse(id, out var userId) && await db.Users.AsNoTracking().AnyAsync(u => u.Id == userId && u.IsActive && u.Role!.Permissions.Any(p => p.Key == permission));
}
static async Task<AppUser?> CurrentUser(HttpContext http, AppDb db)
{
    var id = http.User.FindFirstValue(ClaimTypes.NameIdentifier);
    return int.TryParse(id, out var userId) ? await db.Users.Include(u => u.Role).ThenInclude(r => r!.Permissions).SingleOrDefaultAsync(u => u.Id == userId && u.IsActive) : null;
}
static async Task SignIn(HttpContext http, AppUser user)
{
    var claims = new[] { new Claim(ClaimTypes.NameIdentifier, user.Id.ToString()), new Claim(ClaimTypes.Name, user.Name), new Claim(ClaimTypes.Email, user.Email) };
    await http.SignInAsync(CookieAuthenticationDefaults.AuthenticationScheme, new ClaimsPrincipal(new ClaimsIdentity(claims, CookieAuthenticationDefaults.AuthenticationScheme)));
}
static object ToUser(AppUser user) => new { user.Id, user.Name, user.Email, user.Phone, Role = user.Role?.Name, Permissions = user.Role?.Permissions.Select(p => p.Key).ToArray() ?? [] };
static EmployeeDto ToEmployee(Employee e) => new(e.Id, e.Name, e.Title, e.Department, e.Contract, e.Status, e.UpdatedAt);

static async Task SeedDatabase(WebApplication app)
{
    using var scope = app.Services.CreateScope();
    var db = scope.ServiceProvider.GetRequiredService<AppDb>();
    var hasher = scope.ServiceProvider.GetRequiredService<IPasswordHasher<AppUser>>();
    await db.Database.EnsureCreatedAsync();
    await db.Database.ExecuteSqlRawAsync("CREATE TABLE IF NOT EXISTS LeaveRequests (Id INTEGER NOT NULL CONSTRAINT PK_LeaveRequests PRIMARY KEY AUTOINCREMENT, EmployeeId INTEGER NOT NULL, StartDate TEXT NOT NULL, EndDate TEXT NOT NULL, Reason TEXT NOT NULL, Status TEXT NOT NULL, CreatedAt TEXT NOT NULL, DecisionNote TEXT NULL, CONSTRAINT FK_LeaveRequests_Employees_EmployeeId FOREIGN KEY (EmployeeId) REFERENCES Employees (Id) ON DELETE CASCADE);");
    await db.Database.ExecuteSqlRawAsync("CREATE INDEX IF NOT EXISTS IX_LeaveRequests_EmployeeId ON LeaveRequests (EmployeeId);");
    await db.Database.ExecuteSqlRawAsync("CREATE TABLE IF NOT EXISTS ArchiveEntries (Id TEXT NOT NULL CONSTRAINT PK_ArchiveEntries PRIMARY KEY, Name TEXT NOT NULL, Type TEXT NOT NULL, Size INTEGER NOT NULL, Modified INTEGER NOT NULL, Added INTEGER NOT NULL, Favorite INTEGER NOT NULL, Kind TEXT NOT NULL, Content BLOB NOT NULL);");
    if (!await db.Roles.AnyAsync())
    {
        var admin = new AppRole { Name = "Administrateur", Description = "Accès complet à l’espace de travail." };
        var manager = new AppRole { Name = "Gestionnaire RH", Description = "Gestion des dossiers et consultation des rapports." };
        var reader = new AppRole { Name = "Consultation", Description = "Consultation des informations autorisées." };
        admin.Permissions.AddRange(PermissionCatalog.All.Select(key => new RolePermission { Key = key }));
        manager.Permissions.AddRange(new[] { "dashboard.view", "employees.view", "employees.create", "employees.edit", "leaves.view", "leaves.create", "leaves.approve", "leaves.reject", "archive.view", "archive.create", "archive.edit", "archive.delete", "reports.view", "reports.export" }.Select(key => new RolePermission { Key = key }));
        reader.Permissions.AddRange(new[] { "dashboard.view", "employees.view", "archive.view", "reports.view" }.Select(key => new RolePermission { Key = key }));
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
    var managerRole = await db.Roles.Include(r => r.Permissions).SingleOrDefaultAsync(r => r.Name == "Gestionnaire RH");
    if (managerRole is not null)
    {
        var managerDefaults = new[] { "leaves.view", "leaves.create", "leaves.approve", "leaves.reject", "archive.view", "archive.create", "archive.edit", "archive.delete", "reports.export" };
        var known = managerRole.Permissions.Select(p => p.Key).ToHashSet(StringComparer.Ordinal);
        foreach (var permission in managerDefaults.Where(p => !known.Contains(p))) managerRole.Permissions.Add(new RolePermission { RoleId = managerRole.Id, Key = permission });
        await db.SaveChangesAsync();
    }
    var readerRole = await db.Roles.Include(r => r.Permissions).SingleOrDefaultAsync(r => r.Name == "Consultation");
    if (readerRole is not null && !readerRole.Permissions.Any(p => p.Key == "archive.view"))
    {
        readerRole.Permissions.Add(new RolePermission { RoleId = readerRole.Id, Key = "archive.view" });
        await db.SaveChangesAsync();
    }
    if (!await db.Users.AnyAsync())
    {
        var role = await db.Roles.SingleAsync(r => r.Name == "Administrateur");
        var password = Environment.GetEnvironmentVariable("GRH_ADMIN_PASSWORD");
        if (string.IsNullOrWhiteSpace(password))
        {
            if (app.Environment.IsProduction()) throw new InvalidOperationException("Set GRH_ADMIN_PASSWORD before starting the API in Production.");
            password = "ChangeMe123!";
        }
        var user = new AppUser { Name = "Amina Merabet", Email = Environment.GetEnvironmentVariable("GRH_ADMIN_EMAIL") ?? "admin@template-app.local", RoleId = role.Id, IsActive = true };
        user.PasswordHash = hasher.HashPassword(user, password);
        db.Users.Add(user);
        db.Employees.AddRange(
            new Employee { Name = "Leïla Benali", Title = "Responsable RH", Department = "Ressources humaines", Contract = "CDI", Status = "active", UpdatedAt = DateTimeOffset.UtcNow },
            new Employee { Name = "Yacine Meziane", Title = "Chef de projet", Department = "Transformation", Contract = "CDI", Status = "active", UpdatedAt = DateTimeOffset.UtcNow.AddDays(-1) },
            new Employee { Name = "Sara Haddad", Title = "Analyste financière", Department = "Finances", Contract = "CDD", Status = "leave", UpdatedAt = DateTimeOffset.UtcNow.AddDays(-2) },
            new Employee { Name = "Nassim Kaci", Title = "Administrateur systèmes", Department = "Informatique", Contract = "CDI", Status = "active", UpdatedAt = DateTimeOffset.UtcNow.AddDays(-3) },
            new Employee { Name = "Imane Touati", Title = "Assistante administrative", Department = "Administration", Contract = "CDD", Status = "inactive", UpdatedAt = DateTimeOffset.UtcNow.AddDays(-7) });
        await db.SaveChangesAsync();
    }
    if (!await db.LeaveRequests.AnyAsync())
    {
        var sara = await db.Employees.SingleOrDefaultAsync(e => e.Name == "Sara Haddad");
        var leila = await db.Employees.SingleOrDefaultAsync(e => e.Name == "Leïla Benali");
        var start = DateOnly.FromDateTime(DateTime.Today).AddDays(5).ToString("yyyy-MM-dd");
        if (sara is not null) db.LeaveRequests.Add(new LeaveRequest { EmployeeId = sara.Id, StartDate = start, EndDate = DateOnly.Parse(start).AddDays(3).ToString("yyyy-MM-dd"), Reason = "Congé annuel", Status = "pending", CreatedAt = DateTimeOffset.UtcNow });
        if (leila is not null) db.LeaveRequests.Add(new LeaveRequest { EmployeeId = leila.Id, StartDate = start, EndDate = DateOnly.Parse(start).AddDays(1).ToString("yyyy-MM-dd"), Reason = "Rendez-vous médical", Status = "pending", CreatedAt = DateTimeOffset.UtcNow.AddHours(-3) });
        await db.SaveChangesAsync();
    }
}

sealed class AppDb(DbContextOptions<AppDb> options) : DbContext(options)
{
    public DbSet<AppUser> Users => Set<AppUser>(); public DbSet<AppRole> Roles => Set<AppRole>(); public DbSet<RolePermission> RolePermissions => Set<RolePermission>(); public DbSet<Employee> Employees => Set<Employee>(); public DbSet<LeaveRequest> LeaveRequests => Set<LeaveRequest>(); public DbSet<ArchiveEntry> ArchiveEntries => Set<ArchiveEntry>();
    protected override void OnModelCreating(ModelBuilder model)
    {
        model.Entity<AppUser>().HasIndex(u => u.Email).IsUnique();
        model.Entity<AppRole>().HasIndex(r => r.Name).IsUnique();
        model.Entity<RolePermission>().HasKey(p => new { p.RoleId, p.Key });
        model.Entity<AppRole>().HasMany(r => r.Permissions).WithOne().HasForeignKey(p => p.RoleId).OnDelete(DeleteBehavior.Cascade);
        model.Entity<AppUser>().HasOne(u => u.Role).WithMany().HasForeignKey(u => u.RoleId);
        model.Entity<LeaveRequest>().HasOne(r => r.Employee).WithMany().HasForeignKey(r => r.EmployeeId).OnDelete(DeleteBehavior.Cascade);
    }
}
sealed class AppUser { public int Id { get; set; } public string Name { get; set; } = ""; public string Email { get; set; } = ""; public string? Phone { get; set; } public string PasswordHash { get; set; } = ""; public bool IsActive { get; set; } public int RoleId { get; set; } public AppRole? Role { get; set; } }
sealed class AppRole { public int Id { get; set; } public string Name { get; set; } = ""; public string Description { get; set; } = ""; public List<RolePermission> Permissions { get; set; } = []; }
sealed class RolePermission { public int RoleId { get; set; } public string Key { get; set; } = ""; }
sealed class Employee { public int Id { get; set; } public string Name { get; set; } = ""; public string Title { get; set; } = ""; public string Department { get; set; } = ""; public string Contract { get; set; } = ""; public string Status { get; set; } = "active"; public DateTimeOffset UpdatedAt { get; set; } }
sealed class LeaveRequest { public int Id { get; set; } public int EmployeeId { get; set; } public Employee? Employee { get; set; } public string StartDate { get; set; } = ""; public string EndDate { get; set; } = ""; public string Reason { get; set; } = ""; public string Status { get; set; } = "pending"; public DateTimeOffset CreatedAt { get; set; } public string? DecisionNote { get; set; } }
sealed class ArchiveEntry { public string Id { get; set; } = ""; public string Name { get; set; } = ""; public string Type { get; set; } = ""; public long Size { get; set; } public long Modified { get; set; } public long Added { get; set; } public bool Favorite { get; set; } public string Kind { get; set; } = "file"; public byte[] Content { get; set; } = []; }
record LoginRequest(string Email, string Password); record ProfileRequest(string Name, string Email, string? Phone); record PasswordRequest(string CurrentPassword, string NewPassword); record EmployeeInput(string Name, string Title, string Department, string Contract, string Status); record EmployeeDto(int Id, string Name, string Title, string Department, string Contract, string Status, DateTimeOffset UpdatedAt); record LeaveInput(int EmployeeId, string StartDate, string EndDate, string Reason); record LeaveDecision(string Status, string? Note); record LeaveDto(int Id, int EmployeeId, string EmployeeName, string StartDate, string EndDate, string Reason, string Status, DateTimeOffset CreatedAt); record ArchiveInput(string Id, string Name, string? Type, long Modified, long Added, bool Favorite, string Kind, string? ContentBase64); record ArchiveUpdate(string Name, bool Favorite); record ArchiveDto(string Id, string Name, string Type, long Size, long Modified, long Added, bool Favorite, string Kind, string ContentBase64); record RoleDto(int Id, string Name, string Description, string[] Permissions); record RoleInput(string Name, string? Description); record PermissionUpdate(string[] Permissions); record UserInput(string Name, string Email, string Password, int RoleId);
static class ArchiveMapping { public static ArchiveDto ToArchive(ArchiveEntry entry) => new(entry.Id, entry.Name, entry.Type, entry.Size, entry.Modified, entry.Added, entry.Favorite, entry.Kind, Convert.ToBase64String(entry.Content)); }
static class PermissionCatalog { public static readonly string[] All = ["dashboard.view", "employees.view", "employees.create", "employees.edit", "employees.delete", "leaves.view", "leaves.create", "leaves.approve", "leaves.reject", "archive.view", "archive.create", "archive.edit", "archive.delete", "reports.view", "reports.export", "settings.view", "settings.manage", "users.view", "users.create", "users.edit", "users.delete", "roles.view", "roles.manage"]; }
