using TemplateApp.Application.Contracts.Dtos;
using TemplateApp.Application.Contracts.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace TemplateApp.HttpApi.Controllers;

[ApiController, Authorize, Route("api/archive")]
public sealed class ArchiveController(ITemplateAppApplicationService service) : ApiControllerBase
{
    [HttpGet]
    public async Task<IActionResult> List(CancellationToken cancellationToken) => ToAction(await service.ArchiveAsync(CurrentUserId, cancellationToken));
    [HttpPost]
    public async Task<IActionResult> Create(ArchiveInput input, CancellationToken cancellationToken) => ToAction(await service.CreateArchiveAsync(CurrentUserId, input, cancellationToken));
    [HttpPut("{id}")]
    public async Task<IActionResult> Update(string id, ArchiveUpdate input, CancellationToken cancellationToken) => ToAction(await service.UpdateArchiveAsync(CurrentUserId, id, input, cancellationToken));
    [HttpDelete("{id}")]
    public async Task<IActionResult> Delete(string id, CancellationToken cancellationToken) => ToAction(await service.DeleteArchiveAsync(CurrentUserId, id, cancellationToken));

    [HttpGet("share-users")]
    public async Task<IActionResult> ShareUsers([FromQuery] string? query, CancellationToken cancellationToken) => ToAction(await service.SearchArchiveShareUsersAsync(CurrentUserId, query, cancellationToken));

    [HttpGet("{id}/shares")]
    public async Task<IActionResult> Shares(string id, CancellationToken cancellationToken) => ToAction(await service.ArchiveSharesAsync(CurrentUserId, id, cancellationToken));

    [HttpPost("{id}/shares")]
    public async Task<IActionResult> Share(string id, ArchiveShareInput input, CancellationToken cancellationToken) => ToAction(await service.ShareArchiveAsync(CurrentUserId, id, input, cancellationToken));

    [HttpDelete("{id}/shares/{recipientId:int}")]
    public async Task<IActionResult> StopShare(string id, int recipientId, CancellationToken cancellationToken) => ToAction(await service.StopArchiveShareAsync(CurrentUserId, id, recipientId, cancellationToken));
}
