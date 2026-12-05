using TemplateApp.Application.Contracts.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace TemplateApp.HttpApi.Controllers;

[ApiController, Authorize, Route("api/reports")]
public sealed class ReportsController(ITemplateAppApplicationService service) : ApiControllerBase
{
    [HttpGet("hr-summary")]
    public async Task<IActionResult> HrSummary(CancellationToken cancellationToken) => ToAction(await service.ReportAsync(CurrentUserId, cancellationToken));
}
