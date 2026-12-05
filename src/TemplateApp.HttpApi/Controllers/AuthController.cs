using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;
using TemplateApp.Application.Contracts.Dtos;
using TemplateApp.Application.Contracts.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Configuration;
using Microsoft.IdentityModel.Tokens;

namespace TemplateApp.HttpApi.Controllers;

[ApiController]
[Route("api")]
public sealed class AuthController(ITemplateAppApplicationService service, IConfiguration configuration) : ApiControllerBase
{
    [AllowAnonymous, HttpPost("auth/login")]
    public async Task<IActionResult> Login(LoginRequest input, CancellationToken cancellationToken)
    {
        var result = await service.LoginAsync(input, cancellationToken);
        if (result.StatusCode != 200)
        {
            var detail = result.Value?.ToString() ?? "Adresse e-mail ou mot de passe incorrect.";
            return Problem(detail, statusCode: result.StatusCode);
        }
        var user = (UserDto)result.Value!;
        return Ok(CreateToken(user));
    }

    [Authorize, HttpPost("auth/logout")]
    public IActionResult Logout() => NoContent();

    [AllowAnonymous, HttpGet("auth/me")]
    public async Task<IActionResult> Me(CancellationToken cancellationToken) => ToAction(await service.MeAsync(CurrentUserId, cancellationToken));

    [Authorize, HttpPut("profile")]
    public async Task<IActionResult> UpdateProfile(ProfileRequest input, CancellationToken cancellationToken)
    {
        var result = await service.UpdateProfileAsync(CurrentUserId, input, cancellationToken);
        return ToAction(result);
    }

    [Authorize, HttpPost("profile/password")]
    public async Task<IActionResult> UpdatePassword(PasswordRequest input, CancellationToken cancellationToken) => ToAction(await service.UpdatePasswordAsync(CurrentUserId, input, cancellationToken));

    private AuthResponse CreateToken(UserDto user)
    {
        var issuer = configuration["Jwt:Issuer"] ?? throw new InvalidOperationException("Configure Jwt:Issuer.");
        var audience = configuration["Jwt:Audience"] ?? throw new InvalidOperationException("Configure Jwt:Audience.");
        var secret = configuration["Jwt:SigningKey"] ?? throw new InvalidOperationException("Configure Jwt:SigningKey.");
        if (Encoding.UTF8.GetByteCount(secret) < 32)
            throw new InvalidOperationException("Jwt:SigningKey must contain at least 32 UTF-8 bytes.");

        var expiresAt = DateTimeOffset.UtcNow.AddHours(10);
        var claims = new[]
        {
            new Claim(ClaimTypes.NameIdentifier, user.Id.ToString()),
            new Claim(ClaimTypes.Name, user.Name),
            new Claim(ClaimTypes.Email, user.Email)
        };
        var credentials = new SigningCredentials(new SymmetricSecurityKey(Encoding.UTF8.GetBytes(secret)), SecurityAlgorithms.HmacSha256);
        var token = new JwtSecurityToken(issuer, audience, claims, notBefore: DateTime.UtcNow, expires: expiresAt.UtcDateTime, signingCredentials: credentials);
        return new AuthResponse(new JwtSecurityTokenHandler().WriteToken(token), expiresAt, user);
    }
}
