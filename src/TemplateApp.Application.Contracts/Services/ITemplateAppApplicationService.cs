using TemplateApp.Application.Contracts.Dtos;

namespace TemplateApp.Application.Contracts.Services;

public interface ITemplateAppApplicationService
{
    Task<ApiResult> LoginAsync(LoginRequest input, CancellationToken cancellationToken = default);
    Task<ApiResult> MeAsync(int? userId, CancellationToken cancellationToken = default);
    Task<ApiResult> UpdateProfileAsync(int? userId, ProfileRequest input, CancellationToken cancellationToken = default);
    Task<ApiResult> UpdatePasswordAsync(int? userId, PasswordRequest input, CancellationToken cancellationToken = default);
    Task<ApiResult> DashboardAsync(int? userId, CancellationToken cancellationToken = default);
    Task<ApiResult> EmployeesAsync(int? userId, string? query, string? status, CancellationToken cancellationToken = default);
    Task<ApiResult> CreateEmployeeAsync(int? userId, EmployeeInput input, CancellationToken cancellationToken = default);
    Task<ApiResult> UpdateEmployeeAsync(int? userId, int id, EmployeeInput input, CancellationToken cancellationToken = default);
    Task<ApiResult> DeleteEmployeeAsync(int? userId, int id, CancellationToken cancellationToken = default);
    Task<ApiResult> LeavesAsync(int? userId, CancellationToken cancellationToken = default);
    Task<ApiResult> CreateLeaveAsync(int? userId, LeaveInput input, CancellationToken cancellationToken = default);
    Task<ApiResult> DecideLeaveAsync(int? userId, int id, LeaveDecision input, CancellationToken cancellationToken = default);
    Task<ApiResult> ReportAsync(int? userId, CancellationToken cancellationToken = default);
    Task<ApiResult> ArchiveAsync(int? userId, CancellationToken cancellationToken = default);
    Task<ApiResult> CreateArchiveAsync(int? userId, ArchiveInput input, CancellationToken cancellationToken = default);
    Task<ApiResult> UpdateArchiveAsync(int? userId, string id, ArchiveUpdate input, CancellationToken cancellationToken = default);
    Task<ApiResult> DeleteArchiveAsync(int? userId, string id, CancellationToken cancellationToken = default);
    Task<ApiResult> SearchArchiveShareUsersAsync(int? userId, string? query, CancellationToken cancellationToken = default);
    Task<ApiResult> ArchiveSharesAsync(int? userId, string id, CancellationToken cancellationToken = default);
    Task<ApiResult> ShareArchiveAsync(int? userId, string id, ArchiveShareInput input, CancellationToken cancellationToken = default);
    Task<ApiResult> StopArchiveShareAsync(int? userId, string id, int recipientId, CancellationToken cancellationToken = default);
    Task<ApiResult> RolesAsync(int? userId, CancellationToken cancellationToken = default);
    Task<ApiResult> CreateRoleAsync(int? userId, RoleInput input, CancellationToken cancellationToken = default);
    Task<ApiResult> UpdateRoleAsync(int? userId, int id, RoleInput input, CancellationToken cancellationToken = default);
    Task<ApiResult> UpdateRolePermissionsAsync(int? userId, int id, PermissionUpdate input, CancellationToken cancellationToken = default);
    Task<ApiResult> UsersAsync(int? userId, CancellationToken cancellationToken = default);
    Task<ApiResult> CreateUserAsync(int? userId, UserInput input, CancellationToken cancellationToken = default);
    Task<ApiResult> MessageContactsAsync(int? userId, CancellationToken cancellationToken = default);
    Task<ApiResult> DirectMessagesAsync(int? userId, int contactId, CancellationToken cancellationToken = default);
    Task<ApiResult> SendDirectMessageAsync(int? userId, DirectMessageInput input, CancellationToken cancellationToken = default);
    Task<ApiResult> MessageAttachmentAsync(int? userId, int messageId, CancellationToken cancellationToken = default);
    Task<ApiResult> LocalMailInboxAsync(int? userId, CancellationToken cancellationToken = default);
    Task<ApiResult> LocalMailSentAsync(int? userId, CancellationToken cancellationToken = default);
    Task<ApiResult> SearchLocalMailRecipientsAsync(int? userId, string? query, CancellationToken cancellationToken = default);
    Task<ApiResult> SendLocalMailAsync(int? userId, LocalEmailInput input, CancellationToken cancellationToken = default);
    Task<ApiResult> MarkLocalMailReadAsync(int? userId, int emailId, CancellationToken cancellationToken = default);
    Task<ApiResult> LocalMailAttachmentAsync(int? userId, int emailId, CancellationToken cancellationToken = default);
}
