using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using TemplateApp.Application.Contracts.Dtos;
using TemplateApp.Application.Contracts.Services;

namespace TemplateApp.HttpApi.Controllers;

[ApiController, Authorize, Route("api/fuel-entries")]
public sealed class FuelController(IRentalManagementService service) : ApiControllerBase
{
    [HttpGet] public async Task<IActionResult> List([FromQuery] int? vehicleId, CancellationToken ct) => ToAction(await service.FuelEntriesAsync(CurrentUserId, vehicleId, ct));
    [HttpPost] public async Task<IActionResult> Create(FuelEntryInput input, CancellationToken ct) => ToAction(await service.SaveFuelEntryAsync(CurrentUserId, null, input, ct));
    [HttpPut("{id:int}")] public async Task<IActionResult> Update(int id, FuelEntryInput input, CancellationToken ct) => ToAction(await service.SaveFuelEntryAsync(CurrentUserId, id, input, ct));
    [HttpDelete("{id:int}")] public async Task<IActionResult> Delete(int id, CancellationToken ct) => ToAction(await service.DeleteFuelEntryAsync(CurrentUserId, id, ct));
}
