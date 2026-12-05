namespace TemplateApp.Domain.Entities;

public sealed class Employee
{
    public int Id { get; set; }
    public string Name { get; set; } = "";
    public string Title { get; set; } = "";
    public string Department { get; set; } = "";
    public string Contract { get; set; } = "";
    public string Status { get; set; } = "active";
    public DateTimeOffset UpdatedAt { get; set; }
}
