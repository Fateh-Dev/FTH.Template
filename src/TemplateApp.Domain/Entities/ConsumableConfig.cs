namespace TemplateApp.Domain.Entities;

public sealed class ConsumableConfig
{
    public int Id { get; set; }
    public int VehicleId { get; set; }
    public string Type { get; set; } = "";
    public int IntervalKm { get; set; }
    public int IntervalMonths { get; set; }
    public DateTimeOffset UpdatedAt { get; set; }
}
