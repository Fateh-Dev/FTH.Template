using TemplateApp.Application.Contracts.Dtos;
using TemplateApp.Application.Contracts.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace TemplateApp.HttpApi.Controllers;

[ApiController, Authorize, Route("api/roles")]
public sealed class RolesController(ITemplateAppApplicationService service) : ApiControllerBase
{
    [HttpGet]
    public async Task<IActionResult> List(CancellationToken cancellationToken) => ToAction(await service.RolesAsync(CurrentUserId, cancellationToken));
    [HttpPost]
    public async Task<IActionResult> Create(RoleInput input, CancellationToken cancellationToken) => ToAction(await service.CreateRoleAsync(CurrentUserId, input, cancellationToken));
    [HttpPut("{id:int}")]
    public async Task<IActionResult> Update(int id, RoleInput input, CancellationToken cancellationToken) => ToAction(await service.UpdateRoleAsync(CurrentUserId, id, input, cancellationToken));
    [HttpPut("{id:int}/permissions")]
    public async Task<IActionResult> UpdatePermissions(int id, PermissionUpdate input, CancellationToken cancellationToken) => ToAction(await service.UpdateRolePermissionsAsync(CurrentUserId, id, input, cancellationToken));
}
