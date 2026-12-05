using TemplateApp.Application.Contracts.Dtos;
using TemplateApp.Application.Contracts.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace TemplateApp.HttpApi.Controllers;

[ApiController, Authorize, Route("api/messages")]
public sealed class MessagesController(ITemplateAppApplicationService service) : ApiControllerBase
{
    [HttpGet("contacts")]
    public async Task<IActionResult> Contacts(CancellationToken cancellationToken) =>
        ToAction(await service.MessageContactsAsync(CurrentUserId, cancellationToken));

    [HttpGet("{contactId:int}")]
    public async Task<IActionResult> Conversation(int contactId, CancellationToken cancellationToken) =>
        ToAction(await service.DirectMessagesAsync(CurrentUserId, contactId, cancellationToken));

    [HttpPost, RequestSizeLimit(15 * 1024 * 1024)]
    public async Task<IActionResult> Send(DirectMessageInput input, CancellationToken cancellationToken) =>
        ToAction(await service.SendDirectMessageAsync(CurrentUserId, input, cancellationToken));

    [HttpGet("{messageId:int}/attachment")]
    public async Task<IActionResult> Attachment(int messageId, CancellationToken cancellationToken)
    {
        var result = await service.MessageAttachmentAsync(CurrentUserId, messageId, cancellationToken);
        if (result.StatusCode == 200 && result.Value is MessageAttachmentDto attachment)
            return File(attachment.Content, attachment.ContentType, attachment.Name);
        return ToAction(result);
    }
}
