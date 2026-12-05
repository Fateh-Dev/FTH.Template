namespace TemplateApp.Domain.Entities;

public sealed class AppRole
{
    public int Id { get; set; }
    public string Name { get; set; } = "";
    public string Description { get; set; } = "";
    public List<RolePermission> Permissions { get; set; } = [];
}
