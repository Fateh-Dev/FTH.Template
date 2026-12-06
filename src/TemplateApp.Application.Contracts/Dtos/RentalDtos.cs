namespace TemplateApp.Application.Contracts.Dtos;

public sealed record VehicleInput(string Registration, string Make, string Model, int Year, string Category, string Fuel, string Transmission, string Color, int Seats, decimal DailyRate, decimal PurchasePrice, long Mileage, string Status, string? Notes);
public sealed record VehicleDto(int Id, string Registration, string Make, string Model, int Year, string Category, string Fuel, string Transmission, string Color, int Seats, decimal DailyRate, decimal PurchasePrice, long Mileage, string Status, string? Notes, DateTimeOffset UpdatedAt);
public sealed record RentalClientInput(string Name, string Email, string Phone, string? Address, string? NationalId, string? DriverLicenseNumber, string? DriverLicenseExpiresOn, string? Notes);
public sealed record RentalClientDto(int Id, string Name, string Email, string Phone, string? Address, string? NationalId, string? DriverLicenseNumber, string? DriverLicenseExpiresOn, string? Notes, int RentalCount);
public sealed record RentalContractInput(int ClientId, int VehicleId, string StartDate, string EndDate, long MileageOut, decimal DailyRate, decimal Charges, decimal Deposit, decimal AmountPaid, string PaymentMethod, string Status, string? Notes);
public sealed record RentalReturnInput(long MileageIn, decimal ExtraCharges, decimal AmountPaid);
public sealed record RentalContractDto(int Id, string Number, int ClientId, string ClientName, int VehicleId, string VehicleName, string Registration, string StartDate, string EndDate, string? ReturnedOn, long MileageOut, long? MileageIn, long? Distance, decimal DailyRate, int Days, decimal Charges, decimal Deposit, decimal AmountPaid, decimal Balance, string PaymentMethod, string Status, string? Notes);
public sealed record FleetRecordInput(int VehicleId, string Kind, string Title, string OccurredOn, string? DueOn, long? Mileage, decimal? Amount, string Status, string? Provider, string? Reference, string? Notes);
public sealed record FleetRecordDto(int Id, int VehicleId, string VehicleName, string Registration, string Kind, string Title, string OccurredOn, string? DueOn, long? Mileage, decimal? Amount, string Status, string? Provider, string? Reference, string? Notes);
public sealed record RentalSummaryDto(int Vehicles, int Available, int Rented, int Clients, int ActiveContracts, int PendingContracts, decimal RevenueThisMonth, int OpenAlerts);
public sealed record FleetAlertDto(string Severity, string Kind, string Title, string Vehicle, string DueOn, int? RecordId, int? ClientId);
public sealed record RentalClientSummaryDto(int ClientId, string ClientName, int Contracts, decimal Paid, decimal Outstanding);
public sealed record RentalVehicleSummaryDto(int VehicleId, string Registration, string VehicleName, int Contracts, decimal Paid, decimal Outstanding);
public sealed record RentalReportDto(decimal PaymentsThisMonth, decimal Outstanding, int CompletedContracts, int UnpaidContracts, RentalClientSummaryDto[] TopClients, RentalVehicleSummaryDto[] VehicleActivity, RentalContractDto[] OutstandingContracts);
