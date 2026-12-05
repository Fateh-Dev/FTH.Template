using TemplateApp.Application.Contracts.Dtos;
using TemplateApp.Application.Contracts.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace TemplateApp.HttpApi.Controllers;

[ApiController, Authorize, Route("api/users")]
public sealed class UsersController(ITemplateAppApplicationService service) : ApiControllerBase
{
    [HttpGet]
    public async Task<IActionResult> List(CancellationToken cancellationToken) => ToAction(await service.UsersAsync(CurrentUserId, cancellationToken));
    [HttpPost]
    public async Task<IActionResult> Create(UserInput input, CancellationToken cancellationToken) => ToAction(await service.CreateUserAsync(CurrentUserId, input, cancellationToken));
}
