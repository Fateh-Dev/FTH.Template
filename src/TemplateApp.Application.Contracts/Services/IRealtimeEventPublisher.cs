namespace TemplateApp.Application.Contracts.Services;

public interface IRealtimeEventPublisher
{
    Task ArchiveChangedForUsersAsync(IReadOnlyCollection<int> userIds, string action, string id, string name, CancellationToken cancellationToken = default);
    Task NotifyAsync(string message, CancellationToken cancellationToken = default);
    Task DirectMessageAsync(int senderId, int recipientId, object payload, CancellationToken cancellationToken = default);
    Task LocalMailReceivedAsync(int recipientId, object payload, CancellationToken cancellationToken = default);
}
