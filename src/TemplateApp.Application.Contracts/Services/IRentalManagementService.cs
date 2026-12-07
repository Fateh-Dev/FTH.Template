using TemplateApp.Application.Contracts.Dtos;

namespace TemplateApp.Application.Contracts.Services;

public interface IRentalManagementService
{
    Task<ApiResult> VehiclesAsync(int? userId, string? query, string? status, CancellationToken cancellationToken = default);
    Task<ApiResult> SaveVehicleAsync(int? userId, int? id, VehicleInput input, CancellationToken cancellationToken = default);
    Task<ApiResult> DeleteVehicleAsync(int? userId, int id, CancellationToken cancellationToken = default);
    Task<ApiResult> ClientsAsync(int? userId, string? query, CancellationToken cancellationToken = default);
    Task<ApiResult> SaveClientAsync(int? userId, int? id, RentalClientInput input, CancellationToken cancellationToken = default);
    Task<ApiResult> DeleteClientAsync(int? userId, int id, CancellationToken cancellationToken = default);
    Task<ApiResult> ContractsAsync(int? userId, string? query, string? status, CancellationToken cancellationToken = default);
    Task<ApiResult> SaveContractAsync(int? userId, int? id, RentalContractInput input, CancellationToken cancellationToken = default);
    Task<ApiResult> ReturnContractAsync(int? userId, int id, long mileageIn, decimal extraCharges, decimal amountPaid, CancellationToken cancellationToken = default);
    Task<ApiResult> DeleteContractAsync(int? userId, int id, CancellationToken cancellationToken = default);
    Task<ApiResult> CancelContractAsync(int? userId, int id, CancellationToken cancellationToken = default);
    Task<ApiResult> FleetRecordsAsync(int? userId, string? kind, int? vehicleId, CancellationToken cancellationToken = default);
    Task<ApiResult> SaveFleetRecordAsync(int? userId, int? id, FleetRecordInput input, CancellationToken cancellationToken = default);
    Task<ApiResult> DeleteFleetRecordAsync(int? userId, int id, CancellationToken cancellationToken = default);
    Task<ApiResult> FuelEntriesAsync(int? userId, int? vehicleId, CancellationToken cancellationToken = default);
    Task<ApiResult> SaveFuelEntryAsync(int? userId, int? id, FuelEntryInput input, CancellationToken cancellationToken = default);
    Task<ApiResult> DeleteFuelEntryAsync(int? userId, int id, CancellationToken cancellationToken = default);
    Task<ApiResult> ConsumablesAsync(int? userId, int? vehicleId, CancellationToken cancellationToken = default);
    Task<ApiResult> SaveConsumableConfigAsync(int? userId, ConsumableConfigInput input, CancellationToken cancellationToken = default);
    Task<ApiResult> DeleteConsumableConfigAsync(int? userId, int id, CancellationToken cancellationToken = default);
    Task<ApiResult> FleetAlertSettingsAsync(int? userId, CancellationToken cancellationToken = default);
    Task<ApiResult> SaveFleetAlertSettingsAsync(int? userId, FleetAlertSettingsInput input, CancellationToken cancellationToken = default);
    Task<ApiResult> AuditLogsAsync(int? userId, string? entityType, CancellationToken cancellationToken = default);
    Task<ApiResult> SummaryAsync(int? userId, CancellationToken cancellationToken = default);
    Task<ApiResult> AlertsAsync(int? userId, CancellationToken cancellationToken = default);
    Task<ApiResult> ReportsAsync(int? userId, CancellationToken cancellationToken = default);
}
