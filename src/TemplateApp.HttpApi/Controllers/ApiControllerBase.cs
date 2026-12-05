using System.Security.Claims;
using TemplateApp.Application.Contracts.Dtos;
using Microsoft.AspNetCore.Mvc;

namespace TemplateApp.HttpApi.Controllers;

public abstract class ApiControllerBase : ControllerBase
{
    protected int? CurrentUserId => int.TryParse(User.FindFirstValue(ClaimTypes.NameIdentifier), out var id) ? id : null;

    protected IActionResult ToAction(ApiResult result) => result.StatusCode switch
    {
        200 => Ok(result.Value),
        201 => Created(result.Location, result.Value),
        204 => NoContent(),
        400 => BadRequest(result.Value),
        401 => Unauthorized(),
        403 => Forbid(),
        404 => NotFound(),
        409 => Conflict(result.Value),
        _ => StatusCode(result.StatusCode, result.Value)
    };
}
