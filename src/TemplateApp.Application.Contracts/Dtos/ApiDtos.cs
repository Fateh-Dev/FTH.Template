namespace TemplateApp.Application.Contracts.Dtos;

public sealed record LoginRequest(string Email, string Password);
public sealed record ProfileRequest(string Name, string Email, string? Phone);
public sealed record PasswordRequest(string CurrentPassword, string NewPassword);
public sealed record EmployeeInput(string Name, string Title, string Department, string Contract, string Status);
public sealed record EmployeeDto(int Id, string Name, string Title, string Department, string Contract, string Status, DateTimeOffset UpdatedAt);
public sealed record LeaveInput(int EmployeeId, string StartDate, string EndDate, string Reason);
public sealed record LeaveDecision(string Status, string? Note);
public sealed record LeaveDto(int Id, int EmployeeId, string EmployeeName, string StartDate, string EndDate, string Reason, string Status, DateTimeOffset CreatedAt);
public sealed record ArchiveInput(string Id, string Name, string? Type, long Modified, long Added, bool Favorite, string Kind, string? ContentBase64);
public sealed record ArchiveUpdate(string Name, bool Favorite);
public sealed record ArchiveDto(string Id, string Name, string Type, long Size, long Modified, long Added, bool Favorite, string Kind, string ContentBase64, int? OwnerId);
public sealed record ArchiveShareInput(int UserId);
public sealed record ArchiveShareDto(int UserId, string Name, string Email, DateTimeOffset SharedAt);
public sealed record RoleDto(int Id, string Name, string Description, string[] Permissions);
public sealed record RoleInput(string Name, string? Description);
public sealed record PermissionUpdate(string[] Permissions);
public sealed record UserInput(string Name, string Email, string Password, int RoleId);
public sealed record UserDto(int Id, string Name, string Email, string? Phone, string? Role, string[] Permissions);
public sealed record AuthResponse(string AccessToken, DateTimeOffset ExpiresAt, UserDto User);
public sealed record UserListDto(int Id, string Name, string Email, string Role, int RoleId, bool IsActive);
public sealed record MessageContactDto(int Id, string Name, string Email);
public sealed record DirectMessageInput(int RecipientId, string? Text, string? AttachmentName, string? AttachmentContentType, string? AttachmentContentBase64);
public sealed record DirectMessageDto(int Id, int SenderId, string SenderName, int RecipientId, string RecipientName, string? Text, string? AttachmentName, string? AttachmentContentType, long? AttachmentSize, DateTimeOffset SentAt);
public sealed record MessageAttachmentDto(string Name, string ContentType, byte[] Content);
public sealed record LocalEmailInput(int RecipientId, string Subject, string Body, string? AttachmentName, string? AttachmentContentType, string? AttachmentContentBase64);
public sealed record LocalEmailDto(int Id, int SenderId, string SenderName, int RecipientId, string RecipientName, string Subject, string Body, string? AttachmentName, string? AttachmentContentType, long? AttachmentSize, DateTimeOffset SentAt, bool IsRead, bool IsSent);
public sealed record LocalEmailAttachmentDto(string Name, string ContentType, byte[] Content);
public sealed record CreatedUserDto(int Id, string Name, string Email, int RoleId, bool IsActive);
public sealed record DashboardSummaryDto(int TotalUsers, int ActiveUsers, int Roles, int ArchiveItems);
public sealed record DepartmentSummaryDto(string Department, int Total, int Active);
public sealed record ReportSummaryDto(DateTimeOffset GeneratedAt, int TotalEmployees, int ActiveEmployees, int InactiveEmployees, int EmployeesOnLeave, int PendingLeaveRequests, int ApprovedLeaveRequests, DepartmentSummaryDto[] Departments);

public sealed record ApiResult(int StatusCode, object? Value = null, string? Location = null)
{
    public static ApiResult Ok(object? value = null) => new(200, value);
    public static ApiResult Created(string location, object value) => new(201, value, location);
    public static ApiResult NoContent() => new(204);
    public static ApiResult BadRequest(string error) => new(400, new { error });
    public static ApiResult Unauthorized(string error = "Unauthorized") => new(401, error);
    public static ApiResult Forbidden() => new(403);
    public static ApiResult NotFound() => new(404);
    public static ApiResult Conflict(string error) => new(409, new { error });
}
