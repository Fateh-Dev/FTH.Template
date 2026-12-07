using TemplateApp.Application.Contracts.Services;
using TemplateApp.Application.Services;
using TemplateApp.Domain.Entities;
using TemplateApp.Domain.Repositories;
using TemplateApp.EntityFrameworkCore;
using TemplateApp.HttpApi.Controllers;
using TemplateApp.HttpApi.Host.Services;
using TemplateApp.HttpApi.Realtime;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Diagnostics;
using Microsoft.IdentityModel.Tokens;
using System.Text;
using StackExchange.Redis;

var builder = WebApplication.CreateBuilder(args);
builder.Logging.ClearProviders();
builder.Logging.AddConsole();

var databaseConnection = builder.Configuration.GetConnectionString("Database")
    ?? throw new InvalidOperationException("Configure ConnectionStrings:Database in appsettings.json.");
var redisConnection = builder.Configuration.GetConnectionString("Redis") ?? "localhost:6379,abortConnect=false";
builder.Services.AddDbContext<AppDb>(options =>
{
    DatabaseProviderConfiguration.Configure(options, databaseConnection, builder.Environment.ContentRootPath);
    // Migrations are hand-authored for SQLite and PostgreSQL; the dedicated
    // migrator and development host both apply this reviewed migration list.
    options.ConfigureWarnings(warnings => warnings.Ignore(RelationalEventId.PendingModelChangesWarning));
});
builder.Services.AddScoped(typeof(IRepository<>), typeof(EfRepository<>));
builder.Services.AddScoped<ITemplateAppApplicationService, TemplateAppApplicationService>();
builder.Services.AddScoped<IRentalManagementService, RentalManagementService>();
builder.Services.AddScoped<IPasswordHasher<AppUser>, PasswordHasher<AppUser>>();
builder.Services.AddScoped<IRealtimeEventPublisher, SignalRRealtimeEventPublisher>();
builder.Services.AddControllers().AddApplicationPart(typeof(AuthController).Assembly);
builder.Services.AddStackExchangeRedisCache(options =>
{
    options.Configuration = redisConnection;
    options.InstanceName = "templateapp:";
});
var signalR = builder.Services.AddSignalR();
var useRedisBackplane = builder.Configuration.GetValue("SignalR:UseRedisBackplane", true);
var redisBackplaneConnected = false;
if (useRedisBackplane)
{
    try
    {
        var redisProbeOptions = ConfigurationOptions.Parse(redisConnection);
        redisProbeOptions.AbortOnConnectFail = true;
        redisProbeOptions.ConnectRetry = 0;
        redisProbeOptions.ConnectTimeout = Math.Min(redisProbeOptions.ConnectTimeout, 1500);
        using var redisProbe = await ConnectionMultiplexer.ConnectAsync(redisProbeOptions);
        redisBackplaneConnected = redisProbe.IsConnected;
        if (redisBackplaneConnected) signalR.AddStackExchangeRedis(redisConnection);
    }
    catch (Exception error) when (builder.Environment.IsDevelopment())
    {
        Console.Error.WriteLine($"Redis is unavailable; SignalR is using this server's local in-memory transport. Cross-server realtime requires Redis. {error.Message}");
    }

    if (!redisBackplaneConnected && !builder.Environment.IsDevelopment())
        throw new InvalidOperationException("The SignalR Redis backplane is enabled but Redis is unavailable. Start Redis or set SignalR:UseRedisBackplane=false for a single-server deployment.");
}
var jwtIssuer = builder.Configuration["Jwt:Issuer"] ?? throw new InvalidOperationException("Configure Jwt:Issuer.");
var jwtAudience = builder.Configuration["Jwt:Audience"] ?? throw new InvalidOperationException("Configure Jwt:Audience.");
var jwtSigningKey = builder.Configuration["Jwt:SigningKey"] ?? throw new InvalidOperationException("Configure Jwt:SigningKey.");
if (Encoding.UTF8.GetByteCount(jwtSigningKey) < 32)
    throw new InvalidOperationException("Jwt:SigningKey must contain at least 32 UTF-8 bytes.");
if (!builder.Environment.IsDevelopment() && jwtSigningKey == "development-only-change-this-key-before-deploying-123456")
    throw new InvalidOperationException("Set Jwt:SigningKey to a private deployment secret before running outside Development.");

builder.Services.AddAuthentication(JwtBearerDefaults.AuthenticationScheme).AddJwtBearer(options =>
{
    options.TokenValidationParameters = new TokenValidationParameters
    {
        ValidateIssuer = true,
        ValidIssuer = jwtIssuer,
        ValidateAudience = true,
        ValidAudience = jwtAudience,
        ValidateIssuerSigningKey = true,
        IssuerSigningKey = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(jwtSigningKey)),
        ValidateLifetime = true,
        ClockSkew = TimeSpan.FromSeconds(30),
        NameClaimType = System.Security.Claims.ClaimTypes.Name,
        RoleClaimType = System.Security.Claims.ClaimTypes.Role
    };
    options.Events = new JwtBearerEvents
    {
        OnMessageReceived = context =>
        {
            var accessToken = context.Request.Query["access_token"];
            if (!string.IsNullOrEmpty(accessToken) && context.HttpContext.Request.Path.StartsWithSegments("/hubs/app"))
                context.Token = accessToken;
            return Task.CompletedTask;
        }
    };
});
builder.Services.AddAuthorization();
builder.Services.AddCors(options => options.AddPolicy("frontend", policy => policy.WithOrigins("http://localhost:3000", "http://127.0.0.1:3000").AllowAnyHeader().AllowAnyMethod().AllowCredentials()));

var app = builder.Build();
if (app.Environment.IsDevelopment())
{
    await using var scope = app.Services.CreateAsyncScope();
    var db = scope.ServiceProvider.GetRequiredService<AppDb>();
    await DatabaseMigrationRunner.MigrateAsync(db);
}
app.UseCors("frontend");
app.UseAuthentication();
app.UseAuthorization();
app.MapControllers();
app.MapHub<AppHub>("/hubs/app").RequireAuthorization();
app.Run();
