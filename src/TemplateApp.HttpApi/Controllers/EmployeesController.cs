using TemplateApp.Application.Contracts.Dtos;
using TemplateApp.Application.Contracts.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace TemplateApp.HttpApi.Controllers;

[ApiController, Authorize, Route("api/employees")]
public sealed class EmployeesController(ITemplateAppApplicationService service) : ApiControllerBase
{
    [HttpGet]
    public async Task<IActionResult> List([FromQuery] string? q, [FromQuery] string? status, CancellationToken cancellationToken) => ToAction(await service.EmployeesAsync(CurrentUserId, q, status, cancellationToken));
    [HttpPost]
    public async Task<IActionResult> Create(EmployeeInput input, CancellationToken cancellationToken) => ToAction(await service.CreateEmployeeAsync(CurrentUserId, input, cancellationToken));
    [HttpPut("{id:int}")]
    public async Task<IActionResult> Update(int id, EmployeeInput input, CancellationToken cancellationToken) => ToAction(await service.UpdateEmployeeAsync(CurrentUserId, id, input, cancellationToken));
    [HttpDelete("{id:int}")]
    public async Task<IActionResult> Delete(int id, CancellationToken cancellationToken) => ToAction(await service.DeleteEmployeeAsync(CurrentUserId, id, cancellationToken));
}
