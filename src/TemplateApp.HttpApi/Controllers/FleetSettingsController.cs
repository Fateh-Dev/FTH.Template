using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using TemplateApp.Application.Contracts.Dtos;
using TemplateApp.Application.Contracts.Services;

namespace TemplateApp.HttpApi.Controllers;

[ApiController, Authorize, Route("api/fleet-settings")]
public sealed class FleetSettingsController(IRentalManagementService service) : ApiControllerBase
{
    [HttpGet] public async Task<IActionResult> Read(CancellationToken ct) => ToAction(await service.FleetAlertSettingsAsync(CurrentUserId, ct));
    [HttpPut] public async Task<IActionResult> Save(FleetAlertSettingsInput input, CancellationToken ct) => ToAction(await service.SaveFleetAlertSettingsAsync(CurrentUserId, input, ct));
}
