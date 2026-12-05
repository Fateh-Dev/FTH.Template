namespace TemplateApp.Domain.Shared;

public static class PermissionCatalog
{
    public static readonly string[] All =
    [
        "dashboard.view",
        "archive.view", "archive.create", "archive.edit", "archive.delete", "archive.share",
        "settings.view", "settings.manage",
        "users.view", "users.create", "users.edit", "users.delete", "roles.view", "roles.manage"
    ];
}
