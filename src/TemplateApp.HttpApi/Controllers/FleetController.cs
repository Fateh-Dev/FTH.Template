using TemplateApp.Application.Contracts.Dtos;
using TemplateApp.Application.Contracts.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace TemplateApp.HttpApi.Controllers;

[ApiController, Authorize, Route("api/fleet-records")]
public sealed class FleetController(IRentalManagementService service) : ApiControllerBase
{
    [HttpGet] public async Task<IActionResult> List([FromQuery] string? kind, [FromQuery] int? vehicleId, CancellationToken ct) => ToAction(await service.FleetRecordsAsync(CurrentUserId, kind, vehicleId, ct));
    [HttpPost] public async Task<IActionResult> Create(FleetRecordInput input, CancellationToken ct) => ToAction(await service.SaveFleetRecordAsync(CurrentUserId, null, input, ct));
    [HttpPut("{id:int}")] public async Task<IActionResult> Update(int id, FleetRecordInput input, CancellationToken ct) => ToAction(await service.SaveFleetRecordAsync(CurrentUserId, id, input, ct));
    [HttpDelete("{id:int}")] public async Task<IActionResult> Delete(int id, CancellationToken ct) => ToAction(await service.DeleteFleetRecordAsync(CurrentUserId, id, ct));
}
