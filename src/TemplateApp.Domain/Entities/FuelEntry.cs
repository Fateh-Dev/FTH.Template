namespace TemplateApp.Domain.Entities;

public sealed class FuelEntry
{
    public int Id { get; set; }
    public int VehicleId { get; set; }
    public DateOnly OccurredOn { get; set; }
    public long Odometer { get; set; }
    public decimal Liters { get; set; }
    public decimal Cost { get; set; }
    public bool IsFullTank { get; set; }
    public string? Station { get; set; }
    public string? Notes { get; set; }
    public DateTimeOffset CreatedAt { get; set; }
}
