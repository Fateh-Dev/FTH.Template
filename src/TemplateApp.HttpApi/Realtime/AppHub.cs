using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.SignalR;
using System.Security.Claims;
using TemplateApp.Application.Contracts.Services;

namespace TemplateApp.HttpApi.Realtime;

[Authorize]
public sealed class AppHub(ITemplateAppApplicationService application) : Hub
{
    public const string ArchiveGroup = "archive:readers";

    public override async Task OnConnectedAsync()
    {
        if (int.TryParse(Context.User?.FindFirstValue(ClaimTypes.NameIdentifier), out var userId))
        {
            var access = await application.ArchiveAsync(userId, Context.ConnectionAborted);
            if (access.StatusCode == 200)
                await Groups.AddToGroupAsync(Context.ConnectionId, ArchiveGroup, Context.ConnectionAborted);
        }

        await base.OnConnectedAsync();
    }

}
