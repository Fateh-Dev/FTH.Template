using TemplateApp.Application.Contracts.Dtos;
using TemplateApp.Application.Contracts.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace TemplateApp.HttpApi.Controllers;

[ApiController, Authorize, Route("api/mail")]
public sealed class LocalMailController(ITemplateAppApplicationService service) : ApiControllerBase
{
    [HttpGet("inbox")]
    public async Task<IActionResult> Inbox(CancellationToken cancellationToken) =>
        ToAction(await service.LocalMailInboxAsync(CurrentUserId, cancellationToken));

    [HttpGet("sent")]
    public async Task<IActionResult> Sent(CancellationToken cancellationToken) =>
        ToAction(await service.LocalMailSentAsync(CurrentUserId, cancellationToken));

    [HttpGet("recipients")]
    public async Task<IActionResult> SearchRecipients([FromQuery] string? query, CancellationToken cancellationToken) =>
        ToAction(await service.SearchLocalMailRecipientsAsync(CurrentUserId, query, cancellationToken));

    [HttpPost, RequestSizeLimit(15 * 1024 * 1024)]
    public async Task<IActionResult> Send(LocalEmailInput input, CancellationToken cancellationToken) =>
        ToAction(await service.SendLocalMailAsync(CurrentUserId, input, cancellationToken));

    [HttpPut("{emailId:int}/read")]
    public async Task<IActionResult> MarkRead(int emailId, CancellationToken cancellationToken) =>
        ToAction(await service.MarkLocalMailReadAsync(CurrentUserId, emailId, cancellationToken));

    [HttpGet("{emailId:int}/attachment")]
    public async Task<IActionResult> Attachment(int emailId, CancellationToken cancellationToken)
    {
        var result = await service.LocalMailAttachmentAsync(CurrentUserId, emailId, cancellationToken);
        if (result.StatusCode == 200 && result.Value is LocalEmailAttachmentDto attachment)
            return File(attachment.Content, attachment.ContentType, attachment.Name);
        return ToAction(result);
    }
}
