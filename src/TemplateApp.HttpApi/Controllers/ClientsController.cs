using TemplateApp.Application.Contracts.Dtos;
using TemplateApp.Application.Contracts.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace TemplateApp.HttpApi.Controllers;

[ApiController, Authorize, Route("api/clients")]
public sealed class ClientsController(IRentalManagementService service) : ApiControllerBase
{
    [HttpGet] public async Task<IActionResult> List([FromQuery] string? q, CancellationToken ct) => ToAction(await service.ClientsAsync(CurrentUserId, q, ct));
    [HttpPost] public async Task<IActionResult> Create(RentalClientInput input, CancellationToken ct) => ToAction(await service.SaveClientAsync(CurrentUserId, null, input, ct));
    [HttpPut("{id:int}")] public async Task<IActionResult> Update(int id, RentalClientInput input, CancellationToken ct) => ToAction(await service.SaveClientAsync(CurrentUserId, id, input, ct));
    [HttpDelete("{id:int}")] public async Task<IActionResult> Delete(int id, CancellationToken ct) => ToAction(await service.DeleteClientAsync(CurrentUserId, id, ct));
}
