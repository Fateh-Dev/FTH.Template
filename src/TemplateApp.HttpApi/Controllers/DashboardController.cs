using TemplateApp.Application.Contracts.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace TemplateApp.HttpApi.Controllers;

[ApiController, Authorize, Route("api/dashboard")]
public sealed class DashboardController(ITemplateAppApplicationService service) : ApiControllerBase
{
    [HttpGet("summary")]
    public async Task<IActionResult> Summary(CancellationToken cancellationToken) => ToAction(await service.DashboardAsync(CurrentUserId, cancellationToken));
}
