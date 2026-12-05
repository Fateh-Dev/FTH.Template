using TemplateApp.Application.Contracts.Dtos;
using TemplateApp.Application.Contracts.Services;
using TemplateApp.Application.Mappings;
using TemplateApp.Domain.Entities;
using TemplateApp.Domain.Repositories;
using TemplateApp.Domain.Shared;
using Microsoft.AspNetCore.Identity;
using Microsoft.Extensions.Caching.Distributed;
using System.Text.Json;
using Microsoft.Extensions.Logging;

namespace TemplateApp.Application.Services;

public sealed class TemplateAppApplicationService(
    IRepository<AppUser> users,
    IRepository<AppRole> roles,
    IRepository<RolePermission> permissions,
    IRepository<Employee> employees,
    IRepository<LeaveRequest> leaveRequests,
    IRepository<ArchiveEntry> archiveEntries,
    IRepository<ArchiveShare> archiveShares,
    IRepository<DirectMessage> directMessages,
    IRepository<LocalEmail> localEmails,
    IPasswordHasher<AppUser> passwordHasher,
    IDistributedCache cache,
    IRealtimeEventPublisher realtimeEvents,
    ILogger<TemplateAppApplicationService> logger) : ITemplateAppApplicationService
{
    private const string DashboardCacheKey = "templateapp:dashboard:summary";

    private int VisibleArchiveCount(int? userId) => userId is null || !HasPermission(userId, "archive.view")
        ? 0
        : archiveEntries.Query().Count(entry => entry.OwnerId == userId
            || archiveShares.Query().Any(share => share.ArchiveEntryId == entry.Id && share.UserId == userId));

    private int[] ArchiveAudience(string archiveEntryId, int ownerId) => archiveShares.Query()
        .Where(share => share.ArchiveEntryId == archiveEntryId)
        .Select(share => share.UserId).ToArray().Append(ownerId).Distinct().ToArray();

    public async Task<ApiResult> LoginAsync(LoginRequest input, CancellationToken cancellationToken = default)
    {
        var email = input.Email.Trim().ToLowerInvariant();
        var user = users.Query().SingleOrDefault(candidate => candidate.Email == email && candidate.IsActive);
        if (user is null || passwordHasher.VerifyHashedPassword(user, user.PasswordHash, input.Password) == PasswordVerificationResult.Failed)
            return ApiResult.Unauthorized("Adresse e-mail ou mot de passe incorrect.");
        return ApiResult.Ok(await ToUserAsync(user, cancellationToken));
    }

    public async Task<ApiResult> MeAsync(int? userId, CancellationToken cancellationToken = default)
    {
        var user = await CurrentUserAsync(userId, cancellationToken);
        return user is null ? ApiResult.Unauthorized() : ApiResult.Ok(await ToUserAsync(user, cancellationToken));
    }

    public async Task<ApiResult> UpdateProfileAsync(int? userId, ProfileRequest input, CancellationToken cancellationToken = default)
    {
        var user = await CurrentUserAsync(userId, cancellationToken);
        if (user is null) return ApiResult.Unauthorized();
        if (string.IsNullOrWhiteSpace(input.Name) || string.IsNullOrWhiteSpace(input.Email)) return ApiResult.BadRequest("Le nom et l’adresse e-mail sont obligatoires.");
        var email = input.Email.Trim().ToLowerInvariant();
        if (users.Query().Any(candidate => candidate.Email == email && candidate.Id != user.Id)) return ApiResult.Conflict("Cette adresse e-mail est déjà utilisée.");
        user.Name = input.Name.Trim(); user.Email = email; user.Phone = input.Phone?.Trim();
        await users.SaveChangesAsync(cancellationToken);
        return ApiResult.Ok(await ToUserAsync(user, cancellationToken));
    }

    public async Task<ApiResult> UpdatePasswordAsync(int? userId, PasswordRequest input, CancellationToken cancellationToken = default)
    {
        var user = await CurrentUserAsync(userId, cancellationToken);
        if (user is null) return ApiResult.Unauthorized();
        if (passwordHasher.VerifyHashedPassword(user, user.PasswordHash, input.CurrentPassword) == PasswordVerificationResult.Failed) return ApiResult.BadRequest("Le mot de passe actuel est incorrect.");
        if (input.NewPassword.Length < 8) return ApiResult.BadRequest("Le nouveau mot de passe doit contenir au moins 8 caractères.");
        user.PasswordHash = passwordHasher.HashPassword(user, input.NewPassword);
        await users.SaveChangesAsync(cancellationToken);
        return ApiResult.NoContent();
    }

    public async Task<ApiResult> DashboardAsync(int? userId, CancellationToken cancellationToken = default)
    {
        if (!HasPermission(userId, "dashboard.view")) return ApiResult.Forbidden();
        try
        {
            var cached = await cache.GetStringAsync(DashboardCacheKey, cancellationToken);
            if (cached is not null && JsonSerializer.Deserialize<DashboardSummaryDto>(cached) is { } summary)
                return ApiResult.Ok(summary with { ArchiveItems = VisibleArchiveCount(userId) });
        }
        catch (Exception error) when (error is not OperationCanceledException)
        {
            logger.LogWarning(error, "Redis dashboard cache read failed; serving live data.");
        }

        var result = new DashboardSummaryDto(
            users.Query().Count(),
            users.Query().Count(user => user.IsActive),
            roles.Query().Count(),
            VisibleArchiveCount(userId));
        try
        {
            await cache.SetStringAsync(DashboardCacheKey, JsonSerializer.Serialize(result), new DistributedCacheEntryOptions
            {
                AbsoluteExpirationRelativeToNow = TimeSpan.FromSeconds(30)
            }, cancellationToken);
        }
        catch (Exception error) when (error is not OperationCanceledException)
        {
            logger.LogWarning(error, "Redis dashboard cache write failed; live data remains available.");
        }
        return ApiResult.Ok(result);
    }

    public Task<ApiResult> EmployeesAsync(int? userId, string? query, string? status, CancellationToken cancellationToken = default)
    {
        if (!HasPermission(userId, "employees.view")) return Task.FromResult(ApiResult.Forbidden());
        var source = employees.Query();
        if (!string.IsNullOrWhiteSpace(query)) source = source.Where(e => e.Name.Contains(query) || e.Title.Contains(query) || e.Department.Contains(query));
        if (!string.IsNullOrWhiteSpace(status) && status != "all") source = source.Where(e => e.Status == status);
        var result = source.OrderBy(e => e.Name).Select(ToEmployee).ToList();
        return Task.FromResult(ApiResult.Ok(result));
    }

    public async Task<ApiResult> CreateEmployeeAsync(int? userId, EmployeeInput input, CancellationToken cancellationToken = default)
    {
        if (!HasPermission(userId, "employees.create")) return ApiResult.Forbidden();
        if (string.IsNullOrWhiteSpace(input.Name) || string.IsNullOrWhiteSpace(input.Title)) return ApiResult.BadRequest("Le nom et le poste sont obligatoires.");
        var entity = new Employee { Name = input.Name.Trim(), Title = input.Title.Trim(), Department = input.Department.Trim(), Contract = input.Contract.Trim(), Status = input.Status, UpdatedAt = DateTimeOffset.UtcNow };
        await employees.AddAsync(entity, cancellationToken); await employees.SaveChangesAsync(cancellationToken);
        return ApiResult.Created($"/api/employees/{entity.Id}", ToEmployee(entity));
    }

    public async Task<ApiResult> UpdateEmployeeAsync(int? userId, int id, EmployeeInput input, CancellationToken cancellationToken = default)
    {
        if (!HasPermission(userId, "employees.edit")) return ApiResult.Forbidden();
        var entity = await employees.FindAsync(id, cancellationToken); if (entity is null) return ApiResult.NotFound();
        entity.Name = input.Name.Trim(); entity.Title = input.Title.Trim(); entity.Department = input.Department.Trim(); entity.Contract = input.Contract.Trim(); entity.Status = input.Status; entity.UpdatedAt = DateTimeOffset.UtcNow;
        await employees.SaveChangesAsync(cancellationToken); return ApiResult.Ok(ToEmployee(entity));
    }

    public async Task<ApiResult> DeleteEmployeeAsync(int? userId, int id, CancellationToken cancellationToken = default)
    {
        if (!HasPermission(userId, "employees.delete")) return ApiResult.Forbidden();
        var entity = await employees.FindAsync(id, cancellationToken); if (entity is null) return ApiResult.NotFound();
        employees.Remove(entity); await employees.SaveChangesAsync(cancellationToken); return ApiResult.NoContent();
    }

    public Task<ApiResult> LeavesAsync(int? userId, CancellationToken cancellationToken = default)
    {
        if (!HasPermission(userId, "leaves.view")) return Task.FromResult(ApiResult.Forbidden());
        var names = employees.Query().ToDictionary(employee => employee.Id, employee => employee.Name);
        var items = leaveRequests.Query().OrderByDescending(request => request.StartDate).ToList()
            .Select(request => new LeaveDto(request.Id, request.EmployeeId, names.GetValueOrDefault(request.EmployeeId, ""), request.StartDate, request.EndDate, request.Reason, request.Status, request.CreatedAt)).ToList();
        return Task.FromResult(ApiResult.Ok(items));
    }

    public async Task<ApiResult> CreateLeaveAsync(int? userId, LeaveInput input, CancellationToken cancellationToken = default)
    {
        if (!HasPermission(userId, "leaves.create")) return ApiResult.Forbidden();
        if (string.IsNullOrWhiteSpace(input.Reason) || !DateOnly.TryParse(input.StartDate, out var start) || !DateOnly.TryParse(input.EndDate, out var end) || end < start) return ApiResult.BadRequest("Vérifiez le motif et les dates de la demande.");
        if (!employees.Query().Any(employee => employee.Id == input.EmployeeId)) return ApiResult.BadRequest("L’employé sélectionné est introuvable.");
        var request = new LeaveRequest { EmployeeId = input.EmployeeId, StartDate = start.ToString("yyyy-MM-dd"), EndDate = end.ToString("yyyy-MM-dd"), Reason = input.Reason.Trim(), Status = "pending", CreatedAt = DateTimeOffset.UtcNow };
        await leaveRequests.AddAsync(request, cancellationToken); await leaveRequests.SaveChangesAsync(cancellationToken);
        var employeeName = employees.Query().Where(employee => employee.Id == request.EmployeeId).Select(employee => employee.Name).Single();
        return ApiResult.Created($"/api/leaves/{request.Id}", new LeaveDto(request.Id, request.EmployeeId, employeeName, request.StartDate, request.EndDate, request.Reason, request.Status, request.CreatedAt));
    }

    public async Task<ApiResult> DecideLeaveAsync(int? userId, int id, LeaveDecision input, CancellationToken cancellationToken = default)
    {
        if (input.Status is not ("approved" or "rejected")) return ApiResult.BadRequest("Décision invalide.");
        if (!HasPermission(userId, $"leaves.{(input.Status == "approved" ? "approve" : "reject")}")) return ApiResult.Forbidden();
        var request = await leaveRequests.FindAsync(id, cancellationToken); if (request is null) return ApiResult.NotFound();
        if (request.Status != "pending") return ApiResult.Conflict("Cette demande a déjà été traitée.");
        request.Status = input.Status; request.DecisionNote = input.Note?.Trim(); await leaveRequests.SaveChangesAsync(cancellationToken);
        var employeeName = employees.Query().Where(employee => employee.Id == request.EmployeeId).Select(employee => employee.Name).Single();
        return ApiResult.Ok(new LeaveDto(request.Id, request.EmployeeId, employeeName, request.StartDate, request.EndDate, request.Reason, request.Status, request.CreatedAt));
    }

    public Task<ApiResult> ReportAsync(int? userId, CancellationToken cancellationToken = default)
    {
        if (!HasPermission(userId, "reports.view")) return Task.FromResult(ApiResult.Forbidden());
        var allEmployees = employees.Query().ToList(); var allRequests = leaveRequests.Query().ToList();
        var departments = allEmployees.GroupBy(e => e.Department).OrderBy(group => group.Key).Select(group => new DepartmentSummaryDto(group.Key, group.Count(), group.Count(e => e.Status == "active"))).ToArray();
        return Task.FromResult(ApiResult.Ok(new ReportSummaryDto(DateTimeOffset.UtcNow, allEmployees.Count, allEmployees.Count(e => e.Status == "active"), allEmployees.Count(e => e.Status == "inactive"), allEmployees.Count(e => e.Status == "leave"), allRequests.Count(r => r.Status == "pending"), allRequests.Count(r => r.Status == "approved"), departments)));
    }

    public Task<ApiResult> ArchiveAsync(int? userId, CancellationToken cancellationToken = default)
    {
        if (!HasPermission(userId, "archive.view")) return Task.FromResult(ApiResult.Forbidden());
        var visible = archiveEntries.Query().Where(entry => entry.OwnerId == userId
            || archiveShares.Query().Any(share => share.ArchiveEntryId == entry.Id && share.UserId == userId));
        return Task.FromResult(ApiResult.Ok(visible.OrderByDescending(entry => entry.Added).ToList().Select(ArchiveMapping.ToArchive).ToList()));
    }

    public async Task<ApiResult> CreateArchiveAsync(int? userId, ArchiveInput input, CancellationToken cancellationToken = default)
    {
        if (!HasPermission(userId, "archive.create")) return ApiResult.Forbidden();
        if (string.IsNullOrWhiteSpace(input.Name) || input.Name.Length > 255 || input.Kind is not ("file" or "folder")) return ApiResult.BadRequest("Le nom ou le type de l’élément est invalide.");
        byte[] content;
        try { content = string.IsNullOrEmpty(input.ContentBase64) ? [] : Convert.FromBase64String(input.ContentBase64); }
        catch (FormatException) { return ApiResult.BadRequest("Le contenu du fichier est invalide."); }
        if (content.Length > 15 * 1024 * 1024) return ApiResult.BadRequest("Chaque fichier doit faire 15 Mo maximum.");
        if (input.Kind == "folder" && content.Length > 0) return ApiResult.BadRequest("Un dossier ne peut pas contenir de données de fichier.");
        var entry = new ArchiveEntry { Id = string.IsNullOrWhiteSpace(input.Id) ? Guid.NewGuid().ToString("N") : input.Id, Name = input.Name.Trim(), Type = input.Kind == "folder" ? "folder" : (input.Type ?? "application/octet-stream"), Size = content.Length, Modified = input.Modified, Added = input.Added == 0 ? DateTimeOffset.UtcNow.ToUnixTimeMilliseconds() : input.Added, Favorite = input.Favorite, Kind = input.Kind, Content = content, OwnerId = userId };
        await archiveEntries.AddAsync(entry, cancellationToken); await archiveEntries.SaveChangesAsync(cancellationToken);
        await InvalidateDashboardCacheAsync(cancellationToken);
        await realtimeEvents.ArchiveChangedForUsersAsync([userId!.Value], "created", entry.Id, entry.Name, cancellationToken);
        return ApiResult.Created($"/api/archive/{entry.Id}", ArchiveMapping.ToArchive(entry));
    }

    public async Task<ApiResult> UpdateArchiveAsync(int? userId, string id, ArchiveUpdate input, CancellationToken cancellationToken = default)
    {
        if (!HasPermission(userId, "archive.edit")) return ApiResult.Forbidden();
        var entry = await archiveEntries.FindAsync(id, cancellationToken); if (entry is null || entry.OwnerId != userId) return ApiResult.NotFound();
        if (string.IsNullOrWhiteSpace(input.Name) || input.Name.Length > 255) return ApiResult.BadRequest("Le nom de l’élément est invalide.");
        var audience = ArchiveAudience(entry.Id, entry.OwnerId!.Value);
        entry.Name = input.Name.Trim(); entry.Favorite = input.Favorite; await archiveEntries.SaveChangesAsync(cancellationToken);
        await realtimeEvents.ArchiveChangedForUsersAsync(audience, "updated", entry.Id, entry.Name, cancellationToken);
        return ApiResult.Ok(ArchiveMapping.ToArchive(entry));
    }

    public async Task<ApiResult> DeleteArchiveAsync(int? userId, string id, CancellationToken cancellationToken = default)
    {
        if (!HasPermission(userId, "archive.delete")) return ApiResult.Forbidden();
        var entry = await archiveEntries.FindAsync(id, cancellationToken); if (entry is null || entry.OwnerId != userId) return ApiResult.NotFound();
        var audience = ArchiveAudience(entry.Id, entry.OwnerId!.Value);
        archiveEntries.Remove(entry); await archiveEntries.SaveChangesAsync(cancellationToken);
        await InvalidateDashboardCacheAsync(cancellationToken);
        await realtimeEvents.ArchiveChangedForUsersAsync(audience, "deleted", entry.Id, entry.Name, cancellationToken);
        return ApiResult.NoContent();
    }

    public Task<ApiResult> SearchArchiveShareUsersAsync(int? userId, string? query, CancellationToken cancellationToken = default)
    {
        if (!HasPermission(userId, "archive.share")) return Task.FromResult(ApiResult.Forbidden());
        var term = query?.Trim();
        if (string.IsNullOrWhiteSpace(term) || term.Length < 2) return Task.FromResult(ApiResult.Ok(Array.Empty<MessageContactDto>()));
        term = term[..Math.Min(term.Length, 100)].ToLowerInvariant();
        var matches = users.Query().Where(user => user.IsActive && user.Id != userId
                && permissions.Query().Any(permission => permission.RoleId == user.RoleId && permission.Key == "archive.view")
                && (user.Name.ToLower().Contains(term) || user.Email.ToLower().Contains(term)))
            .OrderBy(user => user.Name).Take(10).Select(user => new MessageContactDto(user.Id, user.Name, user.Email)).ToArray();
        return Task.FromResult(ApiResult.Ok(matches));
    }

    public Task<ApiResult> ArchiveSharesAsync(int? userId, string id, CancellationToken cancellationToken = default)
    {
        if (!HasPermission(userId, "archive.share")) return Task.FromResult(ApiResult.Forbidden());
        var entry = archiveEntries.Query().SingleOrDefault(candidate => candidate.Id == id && candidate.OwnerId == userId);
        if (entry is null) return Task.FromResult(ApiResult.NotFound());
        var rows = archiveShares.Query().Where(share => share.ArchiveEntryId == id).ToArray();
        var ids = rows.Select(share => share.UserId).ToHashSet();
        var names = users.Query().Where(user => ids.Contains(user.Id)).ToDictionary(user => user.Id);
        var result = rows.Where(share => names.ContainsKey(share.UserId)).Select(share => new ArchiveShareDto(share.UserId,
            names[share.UserId].Name, names[share.UserId].Email, share.SharedAt)).OrderBy(share => share.Name).ToArray();
        return Task.FromResult(ApiResult.Ok(result));
    }

    public async Task<ApiResult> ShareArchiveAsync(int? userId, string id, ArchiveShareInput input, CancellationToken cancellationToken = default)
    {
        if (!HasPermission(userId, "archive.share")) return ApiResult.Forbidden();
        var entry = await archiveEntries.FindAsync(id, cancellationToken);
        if (entry is null || entry.OwnerId != userId) return ApiResult.NotFound();
        if (input.UserId == userId) return ApiResult.BadRequest("Vous ne pouvez pas partager un élément avec vous-même.");
        var recipient = users.Query().SingleOrDefault(user => user.Id == input.UserId && user.IsActive
            && permissions.Query().Any(permission => permission.RoleId == user.RoleId && permission.Key == "archive.view"));
        if (recipient is null) return ApiResult.NotFound();
        if (archiveShares.Query().Any(share => share.ArchiveEntryId == id && share.UserId == recipient.Id))
            return ApiResult.Conflict("Cet élément est déjà partagé avec cet utilisateur.");
        var shared = new ArchiveShare { ArchiveEntryId = id, UserId = recipient.Id, SharedAt = DateTimeOffset.UtcNow };
        await archiveShares.AddAsync(shared, cancellationToken);
        await archiveShares.SaveChangesAsync(cancellationToken);
        await realtimeEvents.ArchiveChangedForUsersAsync(ArchiveAudience(entry.Id, entry.OwnerId!.Value), "shared", entry.Id, entry.Name, cancellationToken);
        return ApiResult.Created($"/api/archive/{id}/shares/{recipient.Id}", new ArchiveShareDto(recipient.Id, recipient.Name, recipient.Email, shared.SharedAt));
    }

    public async Task<ApiResult> StopArchiveShareAsync(int? userId, string id, int recipientId, CancellationToken cancellationToken = default)
    {
        if (!HasPermission(userId, "archive.share")) return ApiResult.Forbidden();
        var entry = await archiveEntries.FindAsync(id, cancellationToken);
        if (entry is null || entry.OwnerId != userId) return ApiResult.NotFound();
        var share = archiveShares.Query().SingleOrDefault(item => item.ArchiveEntryId == id && item.UserId == recipientId);
        if (share is null) return ApiResult.NotFound();
        var audience = ArchiveAudience(entry.Id, entry.OwnerId!.Value).Append(recipientId).Distinct().ToArray();
        archiveShares.Remove(share);
        await archiveShares.SaveChangesAsync(cancellationToken);
        await realtimeEvents.ArchiveChangedForUsersAsync(audience, "unshared", entry.Id, entry.Name, cancellationToken);
        return ApiResult.NoContent();
    }

    public Task<ApiResult> RolesAsync(int? userId, CancellationToken cancellationToken = default)
    {
        if (!HasPermission(userId, "roles.view")) return Task.FromResult(ApiResult.Forbidden());
        var items = roles.Query().ToList().Select(role => new RoleDto(role.Id, role.Name, role.Description, permissions.Query().Where(permission => permission.RoleId == role.Id).Select(permission => permission.Key).ToArray())).ToList();
        return Task.FromResult(ApiResult.Ok(items));
    }

    public async Task<ApiResult> CreateRoleAsync(int? userId, RoleInput input, CancellationToken cancellationToken = default)
    {
        if (!HasPermission(userId, "roles.manage")) return ApiResult.Forbidden();
        if (string.IsNullOrWhiteSpace(input.Name)) return ApiResult.BadRequest("Le nom du rôle est obligatoire.");
        var role = new AppRole { Name = input.Name.Trim(), Description = input.Description?.Trim() ?? "" };
        await roles.AddAsync(role, cancellationToken); await roles.SaveChangesAsync(cancellationToken);
        await InvalidateDashboardCacheAsync(cancellationToken);
        await realtimeEvents.NotifyAsync($"Role created: {role.Name}", cancellationToken);
        return ApiResult.Created($"/api/roles/{role.Id}", new RoleDto(role.Id, role.Name, role.Description, []));
    }

    public async Task<ApiResult> UpdateRoleAsync(int? userId, int id, RoleInput input, CancellationToken cancellationToken = default)
    {
        if (!HasPermission(userId, "roles.manage")) return ApiResult.Forbidden();
        var role = await roles.FindAsync(id, cancellationToken); if (role is null) return ApiResult.NotFound();
        if (string.IsNullOrWhiteSpace(input.Name)) return ApiResult.BadRequest("Le nom du rôle est obligatoire.");
        role.Name = input.Name.Trim(); role.Description = input.Description?.Trim() ?? ""; await roles.SaveChangesAsync(cancellationToken);
        return ApiResult.Ok(new RoleDto(role.Id, role.Name, role.Description, []));
    }

    public async Task<ApiResult> UpdateRolePermissionsAsync(int? userId, int id, PermissionUpdate input, CancellationToken cancellationToken = default)
    {
        if (!HasPermission(userId, "roles.manage")) return ApiResult.Forbidden();
        var role = await roles.FindAsync(id, cancellationToken); if (role is null) return ApiResult.NotFound();
        var desired = input.Permissions.Where(PermissionCatalog.All.Contains).ToHashSet(StringComparer.Ordinal);
        var existing = permissions.Query().Where(permission => permission.RoleId == id).ToList();
        foreach (var permission in existing.Where(permission => !desired.Contains(permission.Key))) permissions.Remove(permission);
        var existingKeys = existing.Select(permission => permission.Key).ToHashSet(StringComparer.Ordinal);
        foreach (var key in desired.Except(existingKeys)) await permissions.AddAsync(new RolePermission { RoleId = id, Key = key }, cancellationToken);
        await permissions.SaveChangesAsync(cancellationToken);
        return ApiResult.Ok(new RoleDto(role.Id, role.Name, role.Description, desired.ToArray()));
    }

    public Task<ApiResult> UsersAsync(int? userId, CancellationToken cancellationToken = default)
    {
        if (!HasPermission(userId, "users.view")) return Task.FromResult(ApiResult.Forbidden());
        var items = users.Query().Select(user => new UserListDto(user.Id, user.Name, user.Email, user.Role!.Name, user.RoleId, user.IsActive)).ToList();
        return Task.FromResult(ApiResult.Ok(items));
    }

    public async Task<ApiResult> CreateUserAsync(int? userId, UserInput input, CancellationToken cancellationToken = default)
    {
        if (!HasPermission(userId, "users.create")) return ApiResult.Forbidden();
        var email = input.Email.Trim().ToLowerInvariant();
        if (string.IsNullOrWhiteSpace(input.Name) || input.Password.Length < 8) return ApiResult.BadRequest("Un nom et un mot de passe d’au moins 8 caractères sont requis.");
        if (users.Query().Any(user => user.Email == email)) return ApiResult.Conflict("Cette adresse e-mail est déjà utilisée.");
        if (!roles.Query().Any(role => role.Id == input.RoleId)) return ApiResult.BadRequest("Le rôle sélectionné est invalide.");
        var user = new AppUser { Name = input.Name.Trim(), Email = email, RoleId = input.RoleId, IsActive = true };
        user.PasswordHash = passwordHasher.HashPassword(user, input.Password);
        await users.AddAsync(user, cancellationToken); await users.SaveChangesAsync(cancellationToken);
        await InvalidateDashboardCacheAsync(cancellationToken);
        await realtimeEvents.NotifyAsync($"Account created: {user.Name}", cancellationToken);
        return ApiResult.Created($"/api/users/{user.Id}", new CreatedUserDto(user.Id, user.Name, user.Email, user.RoleId, user.IsActive));
    }

    public Task<ApiResult> MessageContactsAsync(int? userId, CancellationToken cancellationToken = default)
    {
        if (userId is null || !users.Query().Any(user => user.Id == userId && user.IsActive))
            return Task.FromResult(ApiResult.Unauthorized());
        var contacts = users.Query().Where(user => user.IsActive && user.Id != userId)
            .OrderBy(user => user.Name).Select(user => new MessageContactDto(user.Id, user.Name, user.Email)).ToArray();
        return Task.FromResult(ApiResult.Ok(contacts));
    }

    public Task<ApiResult> DirectMessagesAsync(int? userId, int contactId, CancellationToken cancellationToken = default)
    {
        if (userId is null || !users.Query().Any(user => user.Id == userId && user.IsActive))
            return Task.FromResult(ApiResult.Unauthorized());
        if (contactId == userId || !users.Query().Any(user => user.Id == contactId && user.IsActive))
            return Task.FromResult(ApiResult.NotFound());

        var rows = directMessages.Query()
            .Where(message => (message.SenderId == userId && message.RecipientId == contactId)
                || (message.SenderId == contactId && message.RecipientId == userId))
            // SQLite cannot order DateTimeOffset values. The generated message ID is monotonic,
            // so use it for the bounded query and restore chronological order in memory.
            .OrderByDescending(message => message.Id).Take(200)
            .Select(message => new { message.Id, message.SenderId, message.RecipientId, message.Text, message.AttachmentName, message.AttachmentContentType, message.SentAt }).ToArray()
            .OrderBy(message => message.Id).ToArray();
        var names = users.Query().Where(user => user.Id == userId || user.Id == contactId)
            .ToDictionary(user => user.Id, user => user.Name);
        return Task.FromResult(ApiResult.Ok(rows.Select(message => new DirectMessageDto(message.Id,
            message.SenderId, names.GetValueOrDefault(message.SenderId, "Utilisateur"), message.RecipientId,
            names.GetValueOrDefault(message.RecipientId, "Utilisateur"), message.Text, message.AttachmentName,
            message.AttachmentContentType, null, message.SentAt)).ToArray()));
    }

    public async Task<ApiResult> SendDirectMessageAsync(int? userId, DirectMessageInput input, CancellationToken cancellationToken = default)
    {
        var sender = await CurrentUserAsync(userId, cancellationToken);
        if (sender is null) return ApiResult.Unauthorized();
        if (input.RecipientId == sender.Id) return ApiResult.BadRequest("Vous ne pouvez pas vous envoyer un message.");
        var recipient = users.Query().SingleOrDefault(user => user.Id == input.RecipientId && user.IsActive);
        if (recipient is null) return ApiResult.NotFound();

        var text = input.Text?.Trim();
        if (text?.Length > 4000) return ApiResult.BadRequest("Un message ne peut pas dépasser 4 000 caractères.");
        byte[]? content = null;
        string? fileName = null;
        string? contentType = null;
        if (!string.IsNullOrWhiteSpace(input.AttachmentContentBase64))
        {
            try { content = Convert.FromBase64String(input.AttachmentContentBase64); }
            catch (FormatException) { return ApiResult.BadRequest("La pièce jointe est invalide."); }
            if (content.Length == 0 || content.Length > 10 * 1024 * 1024)
                return ApiResult.BadRequest("Une pièce jointe doit faire entre 1 octet et 10 Mo.");
            fileName = Path.GetFileName(input.AttachmentName?.Trim());
            if (string.IsNullOrWhiteSpace(fileName) || fileName.Length > 255)
                return ApiResult.BadRequest("Le nom de la pièce jointe est invalide.");
            contentType = string.IsNullOrWhiteSpace(input.AttachmentContentType) || input.AttachmentContentType.Length > 128
                ? "application/octet-stream" : input.AttachmentContentType.Trim();
        }
        if (string.IsNullOrWhiteSpace(text) && content is null)
            return ApiResult.BadRequest("Saisissez un message ou ajoutez une pièce jointe.");

        var message = new DirectMessage
        {
            SenderId = sender.Id,
            RecipientId = recipient.Id,
            Text = string.IsNullOrWhiteSpace(text) ? null : text,
            AttachmentName = fileName,
            AttachmentContentType = contentType,
            AttachmentContent = content,
            SentAt = DateTimeOffset.UtcNow
        };
        await directMessages.AddAsync(message, cancellationToken);
        await directMessages.SaveChangesAsync(cancellationToken);
        var dto = ToDirectMessage(message, new Dictionary<int, string> { [sender.Id] = sender.Name, [recipient.Id] = recipient.Name });
        await realtimeEvents.DirectMessageAsync(sender.Id, recipient.Id, dto, cancellationToken);
        return ApiResult.Created($"/api/messages/{message.Id}", dto);
    }

    public Task<ApiResult> MessageAttachmentAsync(int? userId, int messageId, CancellationToken cancellationToken = default)
    {
        if (userId is null) return Task.FromResult(ApiResult.Unauthorized());
        var message = directMessages.Query().SingleOrDefault(candidate => candidate.Id == messageId
            && (candidate.SenderId == userId || candidate.RecipientId == userId));
        if (message?.AttachmentContent is null || string.IsNullOrWhiteSpace(message.AttachmentName))
            return Task.FromResult(ApiResult.NotFound());
        return Task.FromResult(ApiResult.Ok(new MessageAttachmentDto(message.AttachmentName,
            message.AttachmentContentType ?? "application/octet-stream", message.AttachmentContent)));
    }

    public Task<ApiResult> LocalMailInboxAsync(int? userId, CancellationToken cancellationToken = default) =>
        Task.FromResult(userId is null || !users.Query().Any(user => user.Id == userId && user.IsActive)
            ? ApiResult.Unauthorized() : LocalMailList(userId.Value, sent: false));

    public Task<ApiResult> LocalMailSentAsync(int? userId, CancellationToken cancellationToken = default) =>
        Task.FromResult(userId is null || !users.Query().Any(user => user.Id == userId && user.IsActive)
            ? ApiResult.Unauthorized() : LocalMailList(userId.Value, sent: true));

    public Task<ApiResult> SearchLocalMailRecipientsAsync(int? userId, string? query, CancellationToken cancellationToken = default)
    {
        if (userId is null || !users.Query().Any(user => user.Id == userId && user.IsActive))
            return Task.FromResult(ApiResult.Unauthorized());
        var term = query?.Trim();
        if (string.IsNullOrWhiteSpace(term) || term.Length < 2)
            return Task.FromResult(ApiResult.Ok(Array.Empty<MessageContactDto>()));
        term = term[..Math.Min(term.Length, 100)].ToLowerInvariant();
        var matches = users.Query().Where(user => user.IsActive && user.Id != userId
                && (user.Name.ToLower().Contains(term) || user.Email.ToLower().Contains(term)))
            .OrderBy(user => user.Name).Take(10)
            .Select(user => new MessageContactDto(user.Id, user.Name, user.Email)).ToArray();
        return Task.FromResult(ApiResult.Ok(matches));
    }

    public async Task<ApiResult> SendLocalMailAsync(int? userId, LocalEmailInput input, CancellationToken cancellationToken = default)
    {
        var sender = await CurrentUserAsync(userId, cancellationToken);
        if (sender is null) return ApiResult.Unauthorized();
        if (input.RecipientId == sender.Id) return ApiResult.BadRequest("Vous ne pouvez pas vous envoyer un courrier.");
        var recipient = users.Query().SingleOrDefault(user => user.Id == input.RecipientId && user.IsActive);
        if (recipient is null) return ApiResult.NotFound();

        var subject = input.Subject?.Trim();
        var body = input.Body?.Trim();
        if (string.IsNullOrWhiteSpace(subject) || subject.Length > 200)
            return ApiResult.BadRequest("L’objet est obligatoire et ne peut pas dépasser 200 caractères.");
        if (string.IsNullOrWhiteSpace(body) || body.Length > 10_000)
            return ApiResult.BadRequest("Le message est obligatoire et ne peut pas dépasser 10 000 caractères.");

        byte[]? content = null;
        string? fileName = null;
        string? contentType = null;
        if (!string.IsNullOrWhiteSpace(input.AttachmentContentBase64))
        {
            try { content = Convert.FromBase64String(input.AttachmentContentBase64); }
            catch (FormatException) { return ApiResult.BadRequest("La pièce jointe est invalide."); }
            if (content.Length == 0 || content.Length > 10 * 1024 * 1024)
                return ApiResult.BadRequest("Une pièce jointe doit faire entre 1 octet et 10 Mo.");
            fileName = Path.GetFileName(input.AttachmentName?.Trim());
            if (string.IsNullOrWhiteSpace(fileName) || fileName.Length > 255)
                return ApiResult.BadRequest("Le nom de la pièce jointe est invalide.");
            contentType = string.IsNullOrWhiteSpace(input.AttachmentContentType) || input.AttachmentContentType.Length > 128
                ? "application/octet-stream" : input.AttachmentContentType.Trim();
        }

        var email = new LocalEmail
        {
            SenderId = sender.Id,
            RecipientId = recipient.Id,
            Subject = subject,
            Body = body,
            AttachmentName = fileName,
            AttachmentContentType = contentType,
            AttachmentContent = content,
            SentAt = DateTimeOffset.UtcNow,
            IsRead = false
        };
        await localEmails.AddAsync(email, cancellationToken);
        await localEmails.SaveChangesAsync(cancellationToken);
        await realtimeEvents.LocalMailReceivedAsync(recipient.Id, new
        {
            id = email.Id,
            senderId = sender.Id,
            senderName = sender.Name,
            subject = email.Subject,
            sentAt = email.SentAt
        }, cancellationToken);
        return ApiResult.Created("/api/mail/sent", ToLocalMail(email, sender.Name, recipient.Name, sent: true));
    }

    public async Task<ApiResult> MarkLocalMailReadAsync(int? userId, int emailId, CancellationToken cancellationToken = default)
    {
        if (userId is null || await CurrentUserAsync(userId, cancellationToken) is null) return ApiResult.Unauthorized();
        var email = localEmails.Query().SingleOrDefault(candidate => candidate.Id == emailId && candidate.RecipientId == userId);
        if (email is null) return ApiResult.NotFound();
        if (!email.IsRead)
        {
            email.IsRead = true;
            await localEmails.SaveChangesAsync(cancellationToken);
        }
        return ApiResult.NoContent();
    }

    public async Task<ApiResult> LocalMailAttachmentAsync(int? userId, int emailId, CancellationToken cancellationToken = default)
    {
        if (userId is null || await CurrentUserAsync(userId, cancellationToken) is null) return ApiResult.Unauthorized();
        var email = localEmails.Query().SingleOrDefault(candidate => candidate.Id == emailId
            && (candidate.SenderId == userId || candidate.RecipientId == userId));
        if (email?.AttachmentContent is null || string.IsNullOrWhiteSpace(email.AttachmentName)) return ApiResult.NotFound();
        return ApiResult.Ok(new LocalEmailAttachmentDto(email.AttachmentName,
            email.AttachmentContentType ?? "application/octet-stream", email.AttachmentContent));
    }

    private ApiResult LocalMailList(int userId, bool sent)
    {
        var rows = (sent
                ? localEmails.Query().Where(email => email.SenderId == userId)
                : localEmails.Query().Where(email => email.RecipientId == userId))
            .OrderByDescending(email => email.Id).Take(200)
            .Select(email => new { email.Id, email.SenderId, email.RecipientId, email.Subject, email.Body, email.AttachmentName, email.AttachmentContentType, email.SentAt, email.IsRead })
            .ToArray();
        var contactIds = rows.Select(email => sent ? email.RecipientId : email.SenderId).Distinct().ToHashSet();
        var names = users.Query().Where(user => contactIds.Contains(user.Id) || user.Id == userId)
            .ToDictionary(user => user.Id, user => user.Name);
        return ApiResult.Ok(rows.Select(email => new LocalEmailDto(email.Id, email.SenderId,
            names.GetValueOrDefault(email.SenderId, "Utilisateur"), email.RecipientId,
            names.GetValueOrDefault(email.RecipientId, "Utilisateur"), email.Subject, email.Body,
            email.AttachmentName, email.AttachmentContentType, null, email.SentAt, email.IsRead, sent)).ToArray());
    }

    private static LocalEmailDto ToLocalMail(LocalEmail email, string senderName, string recipientName, bool sent) =>
        new(email.Id, email.SenderId, senderName, email.RecipientId, recipientName, email.Subject, email.Body,
            email.AttachmentName, email.AttachmentContentType, email.AttachmentContent?.LongLength,
            email.SentAt, email.IsRead, sent);

    private async Task InvalidateDashboardCacheAsync(CancellationToken cancellationToken)
    {
        try { await cache.RemoveAsync(DashboardCacheKey, cancellationToken); }
        catch (Exception error) when (error is not OperationCanceledException)
        {
            logger.LogWarning(error, "Redis dashboard cache invalidation failed.");
        }
    }

    private bool HasPermission(int? userId, string permission)
    {
        if (userId is null) return false;
        var user = users.Query().Where(candidate => candidate.Id == userId && candidate.IsActive).Select(candidate => new { candidate.RoleId }).SingleOrDefault();
        return user is not null && permissions.Query().Any(candidate => candidate.RoleId == user.RoleId && candidate.Key == permission);
    }

    private async Task<AppUser?> CurrentUserAsync(int? userId, CancellationToken cancellationToken) =>
        userId is null ? null : await users.FindAsync(userId.Value, cancellationToken) is { IsActive: true } user ? user : null;

    private async Task<UserDto> ToUserAsync(AppUser user, CancellationToken cancellationToken)
    {
        var role = await roles.FindAsync(user.RoleId, cancellationToken);
        var rolePermissions = permissions.Query().Where(permission => permission.RoleId == user.RoleId).Select(permission => permission.Key).ToArray();
        return new UserDto(user.Id, user.Name, user.Email, user.Phone, role?.Name, rolePermissions);
    }

    private static EmployeeDto ToEmployee(Employee employee) => new(employee.Id, employee.Name, employee.Title, employee.Department, employee.Contract, employee.Status, employee.UpdatedAt);
    private static DirectMessageDto ToDirectMessage(DirectMessage message, IReadOnlyDictionary<int, string> names) =>
        new(message.Id, message.SenderId, names.GetValueOrDefault(message.SenderId, "Utilisateur"), message.RecipientId,
            names.GetValueOrDefault(message.RecipientId, "Utilisateur"), message.Text, message.AttachmentName,
            message.AttachmentContentType, message.AttachmentContent?.LongLength, message.SentAt);
}
