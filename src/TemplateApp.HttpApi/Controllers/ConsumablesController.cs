using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using TemplateApp.Application.Contracts.Dtos;
using TemplateApp.Application.Contracts.Services;

namespace TemplateApp.HttpApi.Controllers;

[ApiController, Authorize, Route("api/consumables")]
public sealed class ConsumablesController(IRentalManagementService service) : ApiControllerBase
{
    [HttpGet] public async Task<IActionResult> List([FromQuery] int? vehicleId, CancellationToken ct) => ToAction(await service.ConsumablesAsync(CurrentUserId, vehicleId, ct));
    [HttpPost] public async Task<IActionResult> Save(ConsumableConfigInput input, CancellationToken ct) => ToAction(await service.SaveConsumableConfigAsync(CurrentUserId, input, ct));
    [HttpDelete("{id:int}")] public async Task<IActionResult> Delete(int id, CancellationToken ct) => ToAction(await service.DeleteConsumableConfigAsync(CurrentUserId, id, ct));
}
