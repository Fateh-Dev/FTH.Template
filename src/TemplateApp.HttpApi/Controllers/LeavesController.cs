using TemplateApp.Application.Contracts.Dtos;
using TemplateApp.Application.Contracts.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace TemplateApp.HttpApi.Controllers;

[ApiController, Authorize, Route("api/leaves")]
public sealed class LeavesController(ITemplateAppApplicationService service) : ApiControllerBase
{
    [HttpGet]
    public async Task<IActionResult> List(CancellationToken cancellationToken) => ToAction(await service.LeavesAsync(CurrentUserId, cancellationToken));
    [HttpPost]
    public async Task<IActionResult> Create(LeaveInput input, CancellationToken cancellationToken) => ToAction(await service.CreateLeaveAsync(CurrentUserId, input, cancellationToken));
    [HttpPut("{id:int}/decision")]
    public async Task<IActionResult> Decide(int id, LeaveDecision input, CancellationToken cancellationToken) => ToAction(await service.DecideLeaveAsync(CurrentUserId, id, input, cancellationToken));
}
