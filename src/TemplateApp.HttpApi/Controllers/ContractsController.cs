using TemplateApp.Application.Contracts.Dtos;
using TemplateApp.Application.Contracts.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace TemplateApp.HttpApi.Controllers;

[ApiController, Authorize, Route("api/contracts")]
public sealed class ContractsController(IRentalManagementService service) : ApiControllerBase
{
    [HttpGet] public async Task<IActionResult> List([FromQuery] string? q, [FromQuery] string? status, CancellationToken ct) => ToAction(await service.ContractsAsync(CurrentUserId, q, status, ct));
    [HttpPost] public async Task<IActionResult> Create(RentalContractInput input, CancellationToken ct) => ToAction(await service.SaveContractAsync(CurrentUserId, null, input, ct));
    [HttpPut("{id:int}")] public async Task<IActionResult> Update(int id, RentalContractInput input, CancellationToken ct) => ToAction(await service.SaveContractAsync(CurrentUserId, id, input, ct));
    [HttpPost("{id:int}/return")] public async Task<IActionResult> Return(int id, RentalReturnInput input, CancellationToken ct) => ToAction(await service.ReturnContractAsync(CurrentUserId, id, input.MileageIn, input.ExtraCharges, input.AmountPaid, ct));
    [HttpDelete("{id:int}")] public async Task<IActionResult> Delete(int id, CancellationToken ct) => ToAction(await service.DeleteContractAsync(CurrentUserId, id, ct));
    [HttpPost("{id:int}/cancel")] public async Task<IActionResult> Cancel(int id, CancellationToken ct) => ToAction(await service.CancelContractAsync(CurrentUserId, id, ct));
}
