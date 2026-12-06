namespace TemplateApp.Domain.Shared;

public static class PermissionCatalog
{
    public static readonly string[] All =
    [
        "dashboard.view",
        "vehicles.view", "vehicles.create", "vehicles.edit", "vehicles.delete",
        "clients.view", "clients.create", "clients.edit", "clients.delete",
        "contracts.view", "contracts.create", "contracts.edit", "contracts.delete", "contracts.return",
        "fleet.view", "fleet.manage", "reports.view",
        "archive.view", "archive.create", "archive.edit", "archive.delete", "archive.share",
        "settings.view", "settings.manage",
        "users.view", "users.create", "users.edit", "users.delete", "roles.view", "roles.manage"
    ];
}
