using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using TemplateApp.Application.Contracts.Services;

namespace TemplateApp.HttpApi.Controllers;

[ApiController, Authorize, Route("api/audit-logs")]
public sealed class AuditLogsController(IRentalManagementService service) : ApiControllerBase
{
    [HttpGet] public async Task<IActionResult> List([FromQuery] string? entityType, CancellationToken ct) => ToAction(await service.AuditLogsAsync(CurrentUserId, entityType, ct));
}
