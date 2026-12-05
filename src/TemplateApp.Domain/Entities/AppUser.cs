namespace TemplateApp.Domain.Entities;

public sealed class AppUser
{
    public int Id { get; set; }
    public string Name { get; set; } = "";
    public string Email { get; set; } = "";
    public string? Phone { get; set; }
    public string PasswordHash { get; set; } = "";
    public bool IsActive { get; set; }
    public int RoleId { get; set; }
    public AppRole? Role { get; set; }
}
