using Microsoft.AspNetCore.SignalR;
using TemplateApp.Application.Contracts.Services;
using TemplateApp.HttpApi.Realtime;

namespace TemplateApp.HttpApi.Host.Services;

public sealed class SignalRRealtimeEventPublisher(
    IHubContext<AppHub> hub,
    ILogger<SignalRRealtimeEventPublisher> logger) : IRealtimeEventPublisher
{
    public Task ArchiveChangedForUsersAsync(IReadOnlyCollection<int> userIds, string action, string id, string name, CancellationToken cancellationToken = default) =>
        PublishArchiveForUsersAsync(userIds, new { action, id, name, occurredAt = DateTimeOffset.UtcNow }, cancellationToken);

    public Task NotifyAsync(string message, CancellationToken cancellationToken = default) =>
        PublishAsync("notificationReceived", new { message, occurredAt = DateTimeOffset.UtcNow }, cancellationToken);

    public Task DirectMessageAsync(int senderId, int recipientId, object payload, CancellationToken cancellationToken = default) =>
        PublishDirectMessageAsync(senderId, recipientId, payload, cancellationToken);

    public Task LocalMailReceivedAsync(int recipientId, object payload, CancellationToken cancellationToken = default) =>
        PublishLocalMailAsync(recipientId, payload, cancellationToken);

    private async Task PublishAsync(string eventName, object payload, CancellationToken cancellationToken)
    {
        try { await hub.Clients.All.SendAsync(eventName, payload, cancellationToken); }
        catch (Exception error) when (error is not OperationCanceledException)
        {
            logger.LogWarning(error, "SignalR event {EventName} could not be published.", eventName);
        }
    }

    private async Task PublishArchiveForUsersAsync(IReadOnlyCollection<int> userIds, object payload, CancellationToken cancellationToken)
    {
        if (userIds.Count == 0) return;
        try { await hub.Clients.Users(userIds.Select(id => id.ToString()).ToArray()).SendAsync("archiveChanged", payload, cancellationToken); }
        catch (Exception error) when (error is not OperationCanceledException)
        {
            logger.LogWarning(error, "A private archive event could not be published.");
        }
    }

    private async Task PublishDirectMessageAsync(int senderId, int recipientId, object payload, CancellationToken cancellationToken)
    {
        try
        {
            await hub.Clients.Users([senderId.ToString(), recipientId.ToString()])
                .SendAsync("directMessageReceived", payload, cancellationToken);
        }
        catch (Exception error) when (error is not OperationCanceledException)
        {
            logger.LogWarning(error, "A direct message realtime event could not be published.");
        }
    }

    private async Task PublishLocalMailAsync(int recipientId, object payload, CancellationToken cancellationToken)
    {
        try
        {
            await hub.Clients.User(recipientId.ToString()).SendAsync("localMailReceived", payload, cancellationToken);
        }
        catch (Exception error) when (error is not OperationCanceledException)
        {
            logger.LogWarning(error, "A local mail realtime event could not be published.");
        }
    }
}
