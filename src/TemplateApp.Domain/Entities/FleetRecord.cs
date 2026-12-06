namespace TemplateApp.Domain.Entities;

public sealed class FleetRecord
{
    public int Id { get; set; }
    public int VehicleId { get; set; }
    public string Kind { get; set; } = "maintenance";
    public string Title { get; set; } = "";
    public DateOnly OccurredOn { get; set; }
    public DateOnly? DueOn { get; set; }
    public long? Mileage { get; set; }
    public decimal? Amount { get; set; }
    public string Status { get; set; } = "scheduled";
    public string? Provider { get; set; }
    public string? Reference { get; set; }
    public string? Notes { get; set; }
    public DateTimeOffset CreatedAt { get; set; }
}
