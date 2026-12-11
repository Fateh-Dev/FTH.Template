using TemplateApp.Application.Contracts.Services;
using TemplateApp.Application.Services;
using TemplateApp.Domain.Entities;
using TemplateApp.Domain.Repositories;
using TemplateApp.EntityFrameworkCore;
using TemplateApp.HttpApi.Controllers;
using TemplateApp.HttpApi.Host.Configuration;
using TemplateApp.HttpApi.Host.Services;
using TemplateApp.HttpApi.Realtime;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Diagnostics;
using Microsoft.IdentityModel.Tokens;
using StackExchange.Redis;
using System.Text;

var builder = WebApplication.CreateBuilder(args);
builder.Logging.ClearProviders();
builder.Logging.AddConsole();

// --- Configuration ---------------------------------------------------------
builder.Services.AddOptions<JwtOptions>()
    .Bind(builder.Configuration.GetSection(JwtOptions.SectionName))
    .ValidateDataAnnotations()
    .Validate(o => Encoding.UTF8.GetByteCount(o.SigningKey) >= 32,
               "Jwt:SigningKey must contain at least 32 UTF-8 bytes.")
    .ValidateOnStart();

builder.Services.AddOptions<CorsOptions>()
    .Bind(builder.Configuration.GetSection(CorsOptions.SectionName));

builder.Services.AddOptions<RedisOptions>()
    .Bind(builder.Configuration.GetSection(RedisOptions.SectionName));

// --- Data access -----------------------------------------------------------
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

// --- Application services --------------------------------------------------
builder.Services.AddScoped<ITemplateAppApplicationService, TemplateAppApplicationService>();
builder.Services.AddScoped<IRentalManagementService, RentalManagementService>();
builder.Services.AddScoped<IPasswordHasher<AppUser>, PasswordHasher<AppUser>>();
builder.Services.AddScoped<IRealtimeEventPublisher, SignalRRealtimeEventPublisher>();

// --- HTTP pipeline ---------------------------------------------------------
builder.Services.AddControllers().AddApplicationPart(typeof(AuthController).Assembly);
builder.Services.AddStackExchangeRedisCache(options =>
{
    options.Configuration = redisConnection;
    options.InstanceName = "templateapp:";
});

// --- SignalR + Redis backplane --------------------------------------------
var signalR = builder.Services.AddSignalR();
var redisOptions = builder.Configuration.GetSection(RedisOptions.SectionName).Get<RedisOptions>() ?? new RedisOptions();
var redisBackplaneConnected = false;
if (redisOptions.UseRedisBackplane)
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
        Console.Error.WriteLine(
            $"Redis is unavailable; SignalR is using this server's local in-memory transport. " +
            $"Cross-server realtime requires Redis. {error.Message}");
    }

    if (!redisBackplaneConnected && !builder.Environment.IsDevelopment())
        throw new InvalidOperationException(
            "The SignalR Redis backplane is enabled but Redis is unavailable. " +
            "Start Redis or set SignalR:UseRedisBackplane=false for a single-server deployment.");
}

// --- Authentication --------------------------------------------------------
var jwt = builder.Configuration.GetSection(JwtOptions.SectionName).Get<JwtOptions>()
    ?? throw new InvalidOperationException("Configure Jwt:Issuer, Audience, SigningKey.");

const string devSigningKey = "development-only-change-this-key-before-deploying-123456";
if (!builder.Environment.IsDevelopment() && jwt.SigningKey == devSigningKey)
    throw new InvalidOperationException("Set Jwt:SigningKey to a private deployment secret before running outside Development.");

builder.Services.AddAuthentication(JwtBearerDefaults.AuthenticationScheme).AddJwtBearer(options =>
{
    options.TokenValidationParameters = new TokenValidationParameters
    {
        ValidateIssuer = true,
        ValidIssuer = jwt.Issuer,
        ValidateAudience = true,
        ValidAudience = jwt.Audience,
        ValidateIssuerSigningKey = true,
        IssuerSigningKey = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(jwt.SigningKey)),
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
            if (!string.IsNullOrEmpty(accessToken) &&
                context.HttpContext.Request.Path.StartsWithSegments("/hubs/app"))
            {
                context.Token = accessToken;
            }
            return Task.CompletedTask;
        }
    };
});
builder.Services.AddAuthorization();

// --- CORS (read from config) ----------------------------------------------
var corsOptions = builder.Configuration.GetSection(CorsOptions.SectionName).Get<CorsOptions>()
    ?? new CorsOptions { AllowedOrigins = ["http://localhost:3000", "http://127.0.0.1:3000"] };
builder.Services.AddCors(options => options.AddPolicy("frontend", policy =>
    policy.WithOrigins(corsOptions.AllowedOrigins)
          .AllowAnyHeader()
          .AllowAnyMethod()
          .AllowCredentials()));

// --- App -------------------------------------------------------------------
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