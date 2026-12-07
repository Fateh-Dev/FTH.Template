namespace TemplateApp.Domain.Entities;

public sealed class FleetAlertSettings
{
    public int Id { get; set; } = 1;
    public string LicenseExpiryDays { get; set; } = "30,15,7";
    public string InsuranceExpiryDays { get; set; } = "30,15,7";
    public string InspectionExpiryDays { get; set; } = "30,15,7";
    public int MaintenanceNotifyDaysBefore { get; set; } = 30;
    public int ConsumableNotifyKmBefore { get; set; } = 500;
    public int ConsumableNotifyDaysBefore { get; set; } = 30;
    public int InactivityDays { get; set; } = 30;
    public DateTimeOffset UpdatedAt { get; set; }
}
