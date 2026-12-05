using TemplateApp.Domain.Entities;
using TemplateApp.DbMigrator;
using TemplateApp.EntityFrameworkCore;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.Hosting;

var builder = Host.CreateApplicationBuilder(new HostApplicationBuilderSettings
{
    Args = args,
    ContentRootPath = AppContext.BaseDirectory
});
var databaseConnection = builder.Configuration.GetConnectionString("Database")
    ?? throw new InvalidOperationException("Configure ConnectionStrings:Database in appsettings.json.");
builder.Services.AddDbContext<AppDb>(options => DatabaseProviderConfiguration.Configure(options, databaseConnection, builder.Environment.ContentRootPath));
builder.Services.AddScoped<IPasswordHasher<AppUser>, PasswordHasher<AppUser>>();

using var host = builder.Build();
await using (var scope = host.Services.CreateAsyncScope())
{
    var db = scope.ServiceProvider.GetRequiredService<AppDb>();
    await DatabaseMigrationRunner.MigrateAsync(db);
}
await DatabaseSeeder.SeedAsync(host.Services, host.Services.GetRequiredService<IHostEnvironment>().IsProduction());
Console.WriteLine($"Database prepared using {(DatabaseProviderConfiguration.IsPostgreSql(databaseConnection) ? "PostgreSQL" : "SQLite")}.");
