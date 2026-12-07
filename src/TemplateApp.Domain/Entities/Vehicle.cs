namespace TemplateApp.Domain.Entities;

public sealed class Vehicle
{
    public int Id { get; set; }
    public string Registration { get; set; } = "";
    public string Make { get; set; } = "";
    public string Model { get; set; } = "";
    public int Year { get; set; }
    public string Category { get; set; } = "";
    public string Fuel { get; set; } = "";
    public string Transmission { get; set; } = "";
    public string Color { get; set; } = "";
    public int Seats { get; set; } = 5;
    public decimal DailyRate { get; set; }
    public decimal PurchasePrice { get; set; }
    public long Mileage { get; set; }
    public string Status { get; set; } = "available";
    public string? Notes { get; set; }
    public string? ImageData { get; set; }
    public string? ThumbnailData { get; set; }
    public DateTimeOffset CreatedAt { get; set; }
    public DateTimeOffset UpdatedAt { get; set; }
}
