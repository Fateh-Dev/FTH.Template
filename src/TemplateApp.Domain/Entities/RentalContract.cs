namespace TemplateApp.Domain.Entities;

public sealed class RentalContract
{
    public int Id { get; set; }
    public string Number { get; set; } = "";
    public int ClientId { get; set; }
    public int VehicleId { get; set; }
    public DateOnly StartDate { get; set; }
    public DateOnly EndDate { get; set; }
    public DateOnly? ReturnedOn { get; set; }
    public long MileageOut { get; set; }
    public long? MileageIn { get; set; }
    public decimal DailyRate { get; set; }
    public decimal Charges { get; set; }
    public decimal Deposit { get; set; }
    public decimal AmountPaid { get; set; }
    public string PaymentMethod { get; set; } = "cash";
    public string Status { get; set; } = "draft";
    public string? Notes { get; set; }
    public DateTimeOffset CreatedAt { get; set; }
    public DateTimeOffset UpdatedAt { get; set; }
}
