using TemplateApp.Application.Contracts.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace TemplateApp.HttpApi.Controllers;

[ApiController, Authorize, Route("api/rental")]
public sealed class RentalDashboardController(IRentalManagementService service) : ApiControllerBase
{
    [HttpGet("summary")] public async Task<IActionResult> Summary(CancellationToken ct) => ToAction(await service.SummaryAsync(CurrentUserId, ct));
    [HttpGet("alerts")] public async Task<IActionResult> Alerts(CancellationToken ct) => ToAction(await service.AlertsAsync(CurrentUserId, ct));
    [HttpGet("reports")] public async Task<IActionResult> Reports(CancellationToken ct) => ToAction(await service.ReportsAsync(CurrentUserId, ct));
}
