namespace TemplateApp.Domain.Entities;

public sealed class LeaveRequest
{
    public int Id { get; set; }
    public int EmployeeId { get; set; }
    public Employee? Employee { get; set; }
    public string StartDate { get; set; } = "";
    public string EndDate { get; set; } = "";
    public string Reason { get; set; } = "";
    public string Status { get; set; } = "pending";
    public DateTimeOffset CreatedAt { get; set; }
    public string? DecisionNote { get; set; }
}
