using TemplateApp.Application.Contracts.Dtos;
using TemplateApp.Application.Contracts.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace TemplateApp.HttpApi.Controllers;

[ApiController, Authorize, Route("api/vehicles")]
public sealed class VehiclesController(IRentalManagementService service) : ApiControllerBase
{
    [HttpGet] public async Task<IActionResult> List([FromQuery] string? q, [FromQuery] string? status, CancellationToken ct) => ToAction(await service.VehiclesAsync(CurrentUserId, q, status, ct));
    [HttpPost] public async Task<IActionResult> Create(VehicleInput input, CancellationToken ct) => ToAction(await service.SaveVehicleAsync(CurrentUserId, null, input, ct));
    [HttpPut("{id:int}")] public async Task<IActionResult> Update(int id, VehicleInput input, CancellationToken ct) => ToAction(await service.SaveVehicleAsync(CurrentUserId, id, input, ct));
    [HttpDelete("{id:int}")] public async Task<IActionResult> Delete(int id, CancellationToken ct) => ToAction(await service.DeleteVehicleAsync(CurrentUserId, id, ct));
}
