
using TemplateApp.Application.Contracts.Dtos;
using TemplateApp.Application.Contracts.Services;
using TemplateApp.Domain.Entities;
using TemplateApp.Domain.Repositories;
using System.Text.Json;

namespace TemplateApp.Application.Services;

public sealed class RentalManagementService(
    IRepository<AppUser> users,
    IRepository<RolePermission> rolePermissions,
    IRepository<Vehicle> vehicles,
    IRepository<RentalClient> clients,
    IRepository<RentalContract> contracts,
    IRepository<FleetRecord> records,
    IRepository<FuelEntry> fuelEntries,
    IRepository<ConsumableConfig> consumableConfigs,
    IRepository<FleetAlertSettings> alertSettings,
    IRepository<AuditLog> auditLogs) : IRentalManagementService
{
    private bool Can(int? id, string permission)
    {
        if (id is null) return false;

        var roleId = users.Query()
            .Where(user => user.Id == id && user.IsActive)
            .Select(user => (int?)user.RoleId)
            .FirstOrDefault();

        return roleId is not null &&
            rolePermissions.Query().Any(permissionRow =>
                permissionRow.RoleId == roleId &&
                permissionRow.Key == permission);
    }

    private async Task AuditAsync(int? userId, string action, string entityType, object entityId, object? before, object? after, CancellationToken ct)
    {
        var userName = userId is null ? "system" : users.Query().Where(user => user.Id == userId).Select(user => user.Name).FirstOrDefault() ?? "unknown";
        await auditLogs.AddAsync(new AuditLog
        {
            UserId = userId,
            UserName = userName,
            Action = action,
            EntityType = entityType,
            EntityId = Convert.ToString(entityId) ?? "",
            BeforeJson = before is null ? null : JsonSerializer.Serialize(before),
            AfterJson = after is null ? null : JsonSerializer.Serialize(after),
            OccurredAt = DateTimeOffset.UtcNow
        }, ct);
    }

    public Task<ApiResult> VehiclesAsync(
        int? userId, string? query, string? status,
        CancellationToken cancellationToken = default)
    {
        if (!Can(userId, "vehicles.view"))
            return Task.FromResult(ApiResult.Forbidden());

        var source = vehicles.Query();

        if (!string.IsNullOrWhiteSpace(query))
            source = source.Where(vehicle =>
                vehicle.Registration.Contains(query) ||
                vehicle.Make.Contains(query) ||
                vehicle.Model.Contains(query));

        if (!string.IsNullOrWhiteSpace(status) && status != "all")
            source = source.Where(vehicle => vehicle.Status == status);

        return Task.FromResult(ApiResult.Ok(
            source.OrderBy(vehicle => vehicle.Registration)
                .ToList()
                .Select(ToDto)
                .ToArray()));
    }

    public async Task<ApiResult> SaveVehicleAsync(
        int? userId, int? id, VehicleInput input,
        CancellationToken cancellationToken = default)
    {
        if (!Can(userId, id is null ? "vehicles.create" : "vehicles.edit"))
            return ApiResult.Forbidden();

        if (string.IsNullOrWhiteSpace(input.Registration) ||
            string.IsNullOrWhiteSpace(input.Make) ||
            string.IsNullOrWhiteSpace(input.Model) ||
            input.Year is < 1950 or > 2200 ||
            input.Seats is < 1 or > 100 ||
            input.DailyRate < 0 ||
            input.Mileage < 0)
        {
            return ApiResult.BadRequest(
                "Vérifiez l’immatriculation, le véhicule, l’année, le nombre de places et le tarif.");
        }

        if (!IsValidVehicleImage(input.ImageData, 8_000_000) ||
            !IsValidVehicleImage(input.ThumbnailData, 500_000) ||
            ((input.ImageData is null) != (input.ThumbnailData is null)))
            return ApiResult.BadRequest("La photo doit être une image PNG, JPEG ou WebP valide, de moins de 8 Mo.");

        var registration = input.Registration.Trim().ToUpperInvariant();

        if (vehicles.Query().Any(vehicle =>
            vehicle.Registration == registration && vehicle.Id != id))
            return ApiResult.Conflict(
                "Cette immatriculation est déjà utilisée.");

        var entity = id is null
            ? new Vehicle { CreatedAt = DateTimeOffset.UtcNow }
            : await vehicles.FindAsync(id.Value, cancellationToken);

        if (entity is null) return ApiResult.NotFound();
        var before = id is null ? null : ToDto(entity);

        entity.Registration = registration;
        entity.Make = input.Make.Trim();
        entity.Model = input.Model.Trim();
        entity.Year = input.Year;
        entity.Category = input.Category.Trim();
        entity.Fuel = input.Fuel.Trim();
        entity.Transmission = input.Transmission.Trim();
        entity.Color = input.Color.Trim();
        entity.Seats = input.Seats;
        entity.DailyRate = input.DailyRate;
        entity.PurchasePrice = input.PurchasePrice;
        entity.Mileage = input.Mileage;

        entity.Status = input.Status is "available" or "maintenance" or "inactive" or "reserved" or "immobilized"
            ? input.Status : "available";

        entity.Notes = input.Notes?.Trim();
        if (input.ImageData is not null)
        {
            entity.ImageData = input.ImageData;
            entity.ThumbnailData = input.ThumbnailData;
        }
        entity.UpdatedAt = DateTimeOffset.UtcNow;

        if (id is null)
        {
            await vehicles.AddAsync(entity, cancellationToken);
            await vehicles.SaveChangesAsync(cancellationToken);
            foreach (var item in DefaultConsumables)
                await consumableConfigs.AddAsync(new ConsumableConfig { VehicleId = entity.Id, Type = item.Type, IntervalKm = item.Km, IntervalMonths = item.Months, UpdatedAt = DateTimeOffset.UtcNow }, cancellationToken);
        }

        await AuditAsync(userId, id is null ? "created" : "updated", "vehicle", entity.Id == 0 ? entity.Registration : entity.Id, before, ToDto(entity), cancellationToken);
        await vehicles.SaveChangesAsync(cancellationToken);

        return id is null
            ? ApiResult.Created($"/api/vehicles/{entity.Id}", ToDto(entity))
            : ApiResult.Ok(ToDto(entity));
    }

    public async Task<ApiResult> DeleteVehicleAsync(
        int? userId, int id,
        CancellationToken cancellationToken = default)
    {
        if (!Can(userId, "vehicles.delete"))
            return ApiResult.Forbidden();

        var vehicle = await vehicles.FindAsync(id, cancellationToken);
        if (vehicle is null) return ApiResult.NotFound();

        // Explicit comparisons for EF Core translation.
        if (contracts.Query().Any(contract =>
            contract.VehicleId == id &&
            (contract.Status == "active" || contract.Status == "draft")))
        {
            return ApiResult.Conflict(
                "Ce véhicule est lié à un contrat en cours.");
        }

        await AuditAsync(userId, "deleted", "vehicle", vehicle.Id, ToDto(vehicle), null, cancellationToken);
        vehicles.Remove(vehicle);
        await vehicles.SaveChangesAsync(cancellationToken);
        return ApiResult.NoContent();
    }

    public Task<ApiResult> ClientsAsync(
        int? userId, string? query,
        CancellationToken cancellationToken = default)
    {
        if (!Can(userId, "clients.view"))
            return Task.FromResult(ApiResult.Forbidden());

        var source = clients.Query();

        if (!string.IsNullOrWhiteSpace(query))
            source = source.Where(client =>
                client.Name.Contains(query) ||
                client.Email.Contains(query) ||
                client.Phone.Contains(query) ||
                (client.DriverLicenseNumber != null &&
                 client.DriverLicenseNumber.Contains(query)));

        var counts = contracts.Query()
            .GroupBy(contract => contract.ClientId)
            .Select(group => new
            {
                Id = group.Key,
                Count = group.Count()
            })
            .ToDictionary(group => group.Id, group => group.Count);

        return Task.FromResult(ApiResult.Ok(
            source.OrderBy(client => client.Name)
                .ToList()
                .Select(client => new RentalClientDto(
                    client.Id,
                    client.Name,
                    client.Email,
                    client.Phone,
                    client.Address,
                    client.NationalId,
                    client.DriverLicenseNumber,
                    client.DriverLicenseExpiresOn?.ToString("yyyy-MM-dd"),
                    client.Notes,
                    counts.GetValueOrDefault(client.Id)))
                .ToArray()));
    }

    public async Task<ApiResult> SaveClientAsync(
        int? userId, int? id, RentalClientInput input,
        CancellationToken cancellationToken = default)
    {
        if (!Can(userId, id is null ? "clients.create" : "clients.edit"))
            return ApiResult.Forbidden();

        if (string.IsNullOrWhiteSpace(input.Name) ||
            string.IsNullOrWhiteSpace(input.Phone))
            return ApiResult.BadRequest(
                "Le nom et le téléphone sont obligatoires.");

        if (!ParseOptionalDate(input.DriverLicenseExpiresOn, out var expiry))
            return ApiResult.BadRequest(
                "La date d’expiration du permis est invalide.");

        var entity = id is null
            ? new RentalClient { CreatedAt = DateTimeOffset.UtcNow }
            : await clients.FindAsync(id.Value, cancellationToken);

        if (entity is null) return ApiResult.NotFound();
        var before = id is null ? null : new { entity.Name, entity.Email, entity.Phone, entity.Address, entity.NationalId, entity.DriverLicenseNumber, entity.DriverLicenseExpiresOn };

        entity.Name = input.Name.Trim();
        entity.Email = input.Email.Trim();
        entity.Phone = input.Phone.Trim();
        entity.Address = input.Address?.Trim();
        entity.NationalId = input.NationalId?.Trim();
        entity.DriverLicenseNumber = input.DriverLicenseNumber?.Trim();
        entity.DriverLicenseExpiresOn = expiry;
        entity.Notes = input.Notes?.Trim();

        if (id is null)
            await clients.AddAsync(entity, cancellationToken);

        await AuditAsync(userId, id is null ? "created" : "updated", "client", entity.Id == 0 ? entity.Name : entity.Id, before, new { entity.Name, entity.Email, entity.Phone, entity.Address, entity.NationalId, entity.DriverLicenseNumber, entity.DriverLicenseExpiresOn }, cancellationToken);
        await clients.SaveChangesAsync(cancellationToken);

        var dto = new RentalClientDto(
            entity.Id,
            entity.Name,
            entity.Email,
            entity.Phone,
            entity.Address,
            entity.NationalId,
            entity.DriverLicenseNumber,
            entity.DriverLicenseExpiresOn?.ToString("yyyy-MM-dd"),
            entity.Notes,
            0);

        return id is null
            ? ApiResult.Created($"/api/clients/{entity.Id}", dto)
            : ApiResult.Ok(dto);
    }

    public async Task<ApiResult> DeleteClientAsync(
        int? userId, int id,
        CancellationToken cancellationToken = default)
    {
        if (!Can(userId, "clients.delete"))
            return ApiResult.Forbidden();

        var client = await clients.FindAsync(id, cancellationToken);
        if (client is null) return ApiResult.NotFound();

        if (contracts.Query().Any(contract => contract.ClientId == id))
            return ApiResult.Conflict(
                "Ce client possède un historique de contrats et ne peut pas être supprimé.");

        await AuditAsync(userId, "deleted", "client", client.Id, client.Name, null, cancellationToken);
        clients.Remove(client);
        await clients.SaveChangesAsync(cancellationToken);
        return ApiResult.NoContent();
    }

    public Task<ApiResult> ContractsAsync(
        int? userId, string? query, string? status,
        CancellationToken cancellationToken = default)
    {
        if (!Can(userId, "contracts.view"))
            return Task.FromResult(ApiResult.Forbidden());

        var source = contracts.Query();

        if (!string.IsNullOrWhiteSpace(status) && status != "all")
            source = source.Where(contract => contract.Status == status);

        // Unnamed tuples: use Item1 and Item2 everywhere.
        var vehicleNames = vehicles.Query().ToDictionary(
            vehicle => vehicle.Id,
            vehicle => (
                vehicle.Make + " " + vehicle.Model,
                vehicle.Registration));

        var clientNames = clients.Query()
            .ToDictionary(client => client.Id, client => client.Name);

        // SQLite cannot translate DateTimeOffset ordering. Materialize the already
        // status-filtered contracts first, then apply the recency sort in memory.
        var items = source.ToList()
            .OrderByDescending(contract => contract.CreatedAt)
            .Select(contract =>
            {
                var vehicle = vehicleNames.GetValueOrDefault(
                    contract.VehicleId, ("", ""));

                return ToContractDto(
                    contract,
                    clientNames.GetValueOrDefault(contract.ClientId, ""),
                    vehicle.Item1,
                    vehicle.Item2);
            })
            .ToArray();
        if (!string.IsNullOrWhiteSpace(query))
            items = items.Where(contract => contract.Number.Contains(query, StringComparison.OrdinalIgnoreCase)
                || contract.ClientName.Contains(query, StringComparison.OrdinalIgnoreCase)
                || contract.Registration.Contains(query, StringComparison.OrdinalIgnoreCase)).ToArray();

        return Task.FromResult(ApiResult.Ok(items));
    }

    public async Task<ApiResult> SaveContractAsync(
        int? userId, int? id, RentalContractInput input,
        CancellationToken cancellationToken = default)
    {
        if (!Can(userId, id is null ? "contracts.create" : "contracts.edit"))
            return ApiResult.Forbidden();

        if (!DateOnly.TryParse(input.StartDate, out var start) ||
            !DateOnly.TryParse(input.EndDate, out var end) ||
            end < start ||
            input.DailyRate < 0 ||
            input.Charges < 0 ||
            input.Deposit < 0 ||
            input.AmountPaid < 0 ||
            input.MileageOut < 0)
        {
            return ApiResult.BadRequest(
                "Vérifiez les dates, le kilométrage et les montants du contrat.");
        }

        var client = await clients.FindAsync(input.ClientId, cancellationToken);
        var vehicle = await vehicles.FindAsync(input.VehicleId, cancellationToken);

        if (client is null || vehicle is null)
            return ApiResult.BadRequest(
                "Sélectionnez un client et un véhicule existants.");

        if (client.DriverLicenseExpiresOn is { } licenseDate &&
            licenseDate < start)
            return ApiResult.Conflict(
                "Le permis de conduire du client expire avant le début de la location.");

        if (vehicle.Status is "maintenance" or "inactive" or "immobilized" || vehicle.Status == "reserved" && (id is null || contracts.Query().FirstOrDefault(contract => contract.Id == id)?.VehicleId != vehicle.Id))
            return ApiResult.Conflict(
                "Ce véhicule n’est pas disponible à la location.");

        var status = input.Status is "draft" or "active" or "cancelled"
            ? input.Status : "draft";

        // Explicit comparisons for EF Core translation.
        if ((status == "active" || status == "draft") &&
            contracts.Query().Any(contract =>
                contract.VehicleId == vehicle.Id &&
                contract.Id != id &&
                (contract.Status == "active" || contract.Status == "draft") &&
                contract.StartDate <= end &&
                contract.EndDate >= start))
        {
            return ApiResult.Conflict(
                "Le véhicule a déjà une réservation sur cette période.");
        }

        var entity = id is null
            ? new RentalContract
            {
                Number = $"LOC-{DateTime.UtcNow:yyyyMMdd}-{Guid.NewGuid():N}"[..21],
                CreatedAt = DateTimeOffset.UtcNow
            }
            : await contracts.FindAsync(id.Value, cancellationToken);

        if (entity is null) return ApiResult.NotFound();
        var before = id is null ? null : new { entity.Number, entity.ClientId, entity.VehicleId, entity.StartDate, entity.EndDate, entity.Status, entity.AmountPaid };

        if (entity.Status == "active" && status != "active")
            return ApiResult.Conflict(
                "Utilisez le retour de véhicule pour clôturer un contrat actif.");

        entity.ClientId = client.Id;
        entity.VehicleId = vehicle.Id;
        entity.StartDate = start;
        entity.EndDate = end;
        entity.MileageOut = input.MileageOut;
        entity.DailyRate = input.DailyRate;
        entity.Charges = input.Charges;
        entity.Deposit = input.Deposit;
        entity.AmountPaid = input.AmountPaid;

        entity.PaymentMethod = input.PaymentMethod is "card" or "transfer" or "cheque"
            ? input.PaymentMethod : "cash";

        entity.Status = status;
        entity.Notes = input.Notes?.Trim();
        entity.UpdatedAt = DateTimeOffset.UtcNow;

        if (id is null)
            await contracts.AddAsync(entity, cancellationToken);

        if (status == "active")
        {
            vehicle.Status = "rented";
            vehicle.Mileage = input.MileageOut;
        }
        else if (status == "draft" && vehicle.Status == "available") vehicle.Status = "reserved";
        else if (status == "cancelled" && vehicle.Status == "reserved") vehicle.Status = "available";

        await AuditAsync(userId, id is null ? "created" : "updated", "contract", entity.Id == 0 ? entity.Number : entity.Id, before, ToContractDto(entity, client.Name, vehicle.Make + " " + vehicle.Model, vehicle.Registration), cancellationToken);
        await contracts.SaveChangesAsync(cancellationToken);

        var dto = ToContractDto(
            entity,
            client.Name,
            vehicle.Make + " " + vehicle.Model,
            vehicle.Registration);

        return id is null
            ? ApiResult.Created($"/api/contracts/{entity.Id}", dto)
            : ApiResult.Ok(dto);
    }

    public async Task<ApiResult> ReturnContractAsync(
        int? userId, int id, long mileageIn,
        decimal extraCharges, decimal amountPaid,
        CancellationToken cancellationToken = default)
    {
        if (!Can(userId, "contracts.return"))
            return ApiResult.Forbidden();

        var contract = await contracts.FindAsync(id, cancellationToken);
        if (contract is null) return ApiResult.NotFound();

        if (contract.Status != "active")
            return ApiResult.Conflict(
                "Seul un contrat actif peut être clôturé.");

        if (mileageIn < contract.MileageOut ||
            extraCharges < 0 ||
            amountPaid < 0)
            return ApiResult.BadRequest(
                "Vérifiez le kilométrage de retour et les montants.");

        var vehicle = await vehicles.FindAsync(
            contract.VehicleId, cancellationToken);

        if (vehicle is null) return ApiResult.NotFound();

        contract.MileageIn = mileageIn;
        contract.ReturnedOn = DateOnly.FromDateTime(DateTime.UtcNow);
        contract.Charges += extraCharges;
        contract.AmountPaid += amountPaid;
        contract.Status = "completed";
        contract.UpdatedAt = DateTimeOffset.UtcNow;

        vehicle.Mileage = mileageIn;
        var remainingStatuses = contracts.Query().Where(item => item.Id != id && item.VehicleId == vehicle.Id).Select(item => item.Status).ToList();
        vehicle.Status = vehicle.Status is "immobilized" or "maintenance" ? vehicle.Status : remainingStatuses.Contains("active") ? "rented" : remainingStatuses.Contains("draft") ? "reserved" : "available";

        await AuditAsync(userId, "returned", "contract", contract.Id, new { contract.Status, contract.MileageOut }, new { contract.Status, contract.MileageIn, contract.ReturnedOn, contract.Charges, contract.AmountPaid }, cancellationToken);
        await contracts.SaveChangesAsync(cancellationToken);

        var clientName = clients.Query()
            .Where(client => client.Id == contract.ClientId)
            .Select(client => client.Name)
            .FirstOrDefault() ?? "";

        return ApiResult.Ok(ToContractDto(
            contract,
            clientName,
            vehicle.Make + " " + vehicle.Model,
            vehicle.Registration));
    }

    public async Task<ApiResult> DeleteContractAsync(
        int? userId, int id,
        CancellationToken cancellationToken = default)
    {
        if (!Can(userId, "contracts.delete"))
            return ApiResult.Forbidden();

        var contract = await contracts.FindAsync(id, cancellationToken);
        if (contract is null) return ApiResult.NotFound();

        if (contract.Status == "active")
            return ApiResult.Conflict(
                "Clôturez le contrat avant de le supprimer.");

        await AuditAsync(userId, "deleted", "contract", contract.Id, new { contract.Number, contract.Status }, null, cancellationToken);
        contracts.Remove(contract);
        await contracts.SaveChangesAsync(cancellationToken);
        return ApiResult.NoContent();
    }

    public async Task<ApiResult> CancelContractAsync(int? userId, int id, CancellationToken cancellationToken = default)
    {
        if (!Can(userId, "contracts.edit")) return ApiResult.Forbidden();
        var contract = await contracts.FindAsync(id, cancellationToken);
        if (contract is null) return ApiResult.NotFound();
        if (contract.Status != "draft") return ApiResult.Conflict("Seul un contrat brouillon peut être annulé.");
        var vehicle = await vehicles.FindAsync(contract.VehicleId, cancellationToken);
        if (vehicle is null) return ApiResult.NotFound();
        contract.Status = "cancelled";
        contract.UpdatedAt = DateTimeOffset.UtcNow;
        var otherStatuses = contracts.Query().Where(item => item.Id != id && item.VehicleId == vehicle.Id).Select(item => item.Status).ToList();
        vehicle.Status = vehicle.Status is "immobilized" or "maintenance" ? vehicle.Status : otherStatuses.Contains("active") ? "rented" : otherStatuses.Contains("draft") ? "reserved" : "available";
        await AuditAsync(userId, "cancelled", "contract", contract.Id, "draft", "cancelled", cancellationToken);
        await contracts.SaveChangesAsync(cancellationToken);
        return ApiResult.Ok(new { contract.Id, ContractStatus = contract.Status, VehicleStatus = vehicle.Status });
    }

    public Task<ApiResult> FleetRecordsAsync(
        int? userId, string? kind, int? vehicleId,
        CancellationToken cancellationToken = default)
    {
        if (!Can(userId, "fleet.view"))
            return Task.FromResult(ApiResult.Forbidden());

        var source = records.Query();

        if (!string.IsNullOrWhiteSpace(kind) && kind != "all")
            source = source.Where(record => record.Kind == kind);

        if (vehicleId is not null)
            source = source.Where(record => record.VehicleId == vehicleId);

        var names = vehicles.Query().ToDictionary(
            vehicle => vehicle.Id,
            vehicle => (
                vehicle.Make + " " + vehicle.Model,
                vehicle.Registration));

        var items = source.OrderByDescending(record => record.OccurredOn)
            .ToList()
            .Select(record =>
            {
                var vehicle = names.GetValueOrDefault(
                    record.VehicleId, ("", ""));

                return ToRecordDto(record, vehicle);
            })
            .ToArray();

        return Task.FromResult(ApiResult.Ok(items));
    }

    public async Task<ApiResult> SaveFleetRecordAsync(
        int? userId, int? id, FleetRecordInput input,
        CancellationToken cancellationToken = default)
    {
        if (!Can(userId, "fleet.manage"))
            return ApiResult.Forbidden();

        var kinds = new[]
        {
            "mileage", "maintenance", "consumable",
            "insurance", "inspection"
        };

        if (!kinds.Contains(input.Kind) ||
            string.IsNullOrWhiteSpace(input.Title) ||
            !DateOnly.TryParse(input.OccurredOn, out var occurred) ||
            !ParseOptionalDate(input.DueOn, out var due) ||
            input.Amount < 0 ||
            input.Mileage < 0)
        {
            return ApiResult.BadRequest(
                "Vérifiez le type, le titre, les dates et les montants de l’opération.");
        }

        var vehicle = await vehicles.FindAsync(
            input.VehicleId, cancellationToken);

        if (vehicle is null)
            return ApiResult.BadRequest("Véhicule introuvable.");

        var entity = id is null
            ? new FleetRecord { CreatedAt = DateTimeOffset.UtcNow }
            : await records.FindAsync(id.Value, cancellationToken);

        if (entity is null) return ApiResult.NotFound();
        var before = id is null ? null : new { entity.VehicleId, entity.Kind, entity.Title, entity.OccurredOn, entity.DueOn, entity.Mileage, entity.Amount, entity.Status };

        entity.VehicleId = input.VehicleId;
        entity.Kind = input.Kind;
        entity.Title = input.Title.Trim();
        entity.OccurredOn = occurred;
        entity.DueOn = due;
        entity.Mileage = input.Mileage;
        entity.Amount = input.Amount;

        entity.Status = input.Status is "scheduled" or "in-progress" or "completed" or "valid"
            ? input.Status : "scheduled";

        entity.Provider = input.Provider?.Trim();
        entity.Reference = input.Reference?.Trim();
        entity.Notes = input.Notes?.Trim();

        if (id is null)
            await records.AddAsync(entity, cancellationToken);

        if (input.Kind == "mileage" && input.Mileage is { } mileage)
            vehicle.Mileage = Math.Max(vehicle.Mileage, mileage);
        if (input.Kind == "maintenance")
        {
            if (entity.Status == "in-progress") vehicle.Status = "maintenance";
            else if (vehicle.Status == "maintenance" && !records.Query().Any(record => record.Id != entity.Id && record.VehicleId == vehicle.Id && record.Kind == "maintenance" && record.Status == "in-progress")) vehicle.Status = "available";
        }

        await AuditAsync(userId, id is null ? "created" : "updated", "fleet-record", entity.Id == 0 ? entity.Title : entity.Id, before, ToRecordDto(entity, (vehicle.Make + " " + vehicle.Model, vehicle.Registration)), cancellationToken);
        await records.SaveChangesAsync(cancellationToken);

        var dto = ToRecordDto(
            entity,
            (vehicle.Make + " " + vehicle.Model, vehicle.Registration));

        return id is null
            ? ApiResult.Created($"/api/fleet-records/{entity.Id}", dto)
            : ApiResult.Ok(dto);
    }

    public async Task<ApiResult> DeleteFleetRecordAsync(
        int? userId, int id,
        CancellationToken cancellationToken = default)
    {
        if (!Can(userId, "fleet.manage"))
            return ApiResult.Forbidden();

        var entity = await records.FindAsync(id, cancellationToken);
        if (entity is null) return ApiResult.NotFound();

        var vehicle = await vehicles.FindAsync(entity.VehicleId, cancellationToken);

        await AuditAsync(userId, "deleted", "fleet-record", entity.Id, new { entity.VehicleId, entity.Kind, entity.Title }, null, cancellationToken);
        records.Remove(entity);
        if (vehicle is not null && entity.Kind == "maintenance" && entity.Status == "in-progress" && vehicle.Status == "maintenance")
        {
            var anotherInProgress = records.Query().Any(record => record.Id != entity.Id && record.VehicleId == vehicle.Id && record.Kind == "maintenance" && record.Status == "in-progress");
            if (!anotherInProgress)
            {
                var contractStatuses = contracts.Query().Where(contract => contract.VehicleId == vehicle.Id).Select(contract => contract.Status).ToList();
                vehicle.Status = contractStatuses.Contains("active") ? "rented" : contractStatuses.Contains("draft") ? "reserved" : "available";
            }
        }
        await records.SaveChangesAsync(cancellationToken);
        return ApiResult.NoContent();
    }

    public Task<ApiResult> FuelEntriesAsync(int? userId, int? vehicleId, CancellationToken cancellationToken = default)
    {
        if (!Can(userId, "fleet.view")) return Task.FromResult(ApiResult.Forbidden());
        var vehicleMap = vehicles.Query().ToDictionary(v => v.Id, v => (Name: v.Make + " " + v.Model, v.Registration));
        var all = fuelEntries.Query().ToList().Where(entry => vehicleId is null || entry.VehicleId == vehicleId)
            .GroupBy(entry => entry.VehicleId).SelectMany(group =>
            {
                var ordered = group.OrderBy(entry => entry.OccurredOn).ThenBy(entry => entry.Odometer).ToList();
                var result = new List<(FuelEntry Entry, decimal? Consumption)>();
                long? previousFullOdometer = null;
                decimal litersSinceFull = 0;
                foreach (var item in ordered)
                {
                    decimal? consumption = null;
                    if (previousFullOdometer is not null)
                    {
                        litersSinceFull += item.Liters;
                        if (item.IsFullTank && item.Odometer > previousFullOdometer)
                        {
                            consumption = Math.Round(litersSinceFull * 100m / (item.Odometer - previousFullOdometer.Value), 2);
                            previousFullOdometer = item.Odometer;
                            litersSinceFull = 0;
                        }
                    }
                    else if (item.IsFullTank) previousFullOdometer = item.Odometer;
                    result.Add((item, consumption));
                }
                return result;
            })
            .OrderByDescending(row => row.Entry.OccurredOn)
            .Select(row =>
            {
                var vehicle = vehicleMap.GetValueOrDefault(row.Entry.VehicleId, (Name: "", Registration: ""));
                return new FuelEntryDto(row.Entry.Id, row.Entry.VehicleId, vehicle.Name, vehicle.Registration, row.Entry.OccurredOn.ToString("yyyy-MM-dd"), row.Entry.Odometer, row.Entry.Liters, row.Entry.Cost, row.Entry.IsFullTank, row.Consumption, row.Entry.Station, row.Entry.Notes);
            }).ToArray();
        return Task.FromResult(ApiResult.Ok(all));
    }

    public async Task<ApiResult> SaveFuelEntryAsync(int? userId, int? id, FuelEntryInput input, CancellationToken cancellationToken = default)
    {
        if (!Can(userId, "fleet.manage")) return ApiResult.Forbidden();
        if (!DateOnly.TryParse(input.OccurredOn, out var date) || input.Odometer < 0 || input.Liters <= 0 || input.Cost < 0 || input.Station?.Length > 120)
            return ApiResult.BadRequest("Vérifiez la date, le kilométrage, le volume et le coût du plein.");
        var vehicle = await vehicles.FindAsync(input.VehicleId, cancellationToken);
        if (vehicle is null) return ApiResult.BadRequest("Véhicule introuvable.");
        var entry = id is null ? new FuelEntry { CreatedAt = DateTimeOffset.UtcNow } : await fuelEntries.FindAsync(id.Value, cancellationToken);
        if (entry is null) return ApiResult.NotFound();
        entry.VehicleId = input.VehicleId; entry.OccurredOn = date; entry.Odometer = input.Odometer; entry.Liters = input.Liters; entry.Cost = input.Cost; entry.IsFullTank = input.IsFullTank; entry.Station = input.Station?.Trim(); entry.Notes = input.Notes?.Trim();
        if (id is null) await fuelEntries.AddAsync(entry, cancellationToken);
        vehicle.Mileage = Math.Max(vehicle.Mileage, input.Odometer); vehicle.UpdatedAt = DateTimeOffset.UtcNow;
        await AuditAsync(userId, id is null ? "created" : "updated", "fuel-entry", entry.Id == 0 ? $"{vehicle.Registration}:{date:yyyy-MM-dd}" : entry.Id, null, input, cancellationToken);
        await fuelEntries.SaveChangesAsync(cancellationToken);
        return id is null ? ApiResult.Created($"/api/fuel-entries/{entry.Id}", new { entry.Id }) : ApiResult.Ok(new { entry.Id });
    }

    public async Task<ApiResult> DeleteFuelEntryAsync(int? userId, int id, CancellationToken cancellationToken = default)
    {
        if (!Can(userId, "fleet.manage")) return ApiResult.Forbidden();
        var entry = await fuelEntries.FindAsync(id, cancellationToken);
        if (entry is null) return ApiResult.NotFound();
        await AuditAsync(userId, "deleted", "fuel-entry", id, new { entry.VehicleId, entry.OccurredOn, entry.Liters, entry.Cost }, null, cancellationToken);
        fuelEntries.Remove(entry); await fuelEntries.SaveChangesAsync(cancellationToken); return ApiResult.NoContent();
    }

    public Task<ApiResult> ConsumablesAsync(int? userId, int? vehicleId, CancellationToken cancellationToken = default)
    {
        if (!Can(userId, "fleet.view")) return Task.FromResult(ApiResult.Forbidden());
        var vehicleMap = vehicles.Query().ToDictionary(v => v.Id, v => (Vehicle: v, Name: v.Make + " " + v.Model, v.Registration));
        var history = records.Query().Where(r => r.Kind == "consumable" && r.Status == "completed").ToList();
        var today = DateOnly.FromDateTime(DateTime.UtcNow);
        var margin = alertSettings.Query().OrderBy(settings => settings.Id).FirstOrDefault() ?? new FleetAlertSettings();
        var output = new List<ConsumableStatusDto>();
        foreach (var config in consumableConfigs.Query().ToList().Where(c => vehicleId is null || c.VehicleId == vehicleId))
        {
            if (!vehicleMap.TryGetValue(config.VehicleId, out var vehicle)) continue;
            var last = history.Where(r => r.VehicleId == config.VehicleId && string.Equals(r.Title, config.Type, StringComparison.OrdinalIgnoreCase)).OrderByDescending(r => r.OccurredOn).FirstOrDefault();
            var nextDue = last is not null && config.IntervalMonths > 0 ? last.OccurredOn.AddMonths(config.IntervalMonths) : (DateOnly?)null;
            var dueMileage = last?.Mileage is { } lastMileage && config.IntervalKm > 0 ? lastMileage + config.IntervalKm : (long?)null;
            var dueDate = nextDue is not null && nextDue <= today.AddDays(margin.ConsumableNotifyDaysBefore);
            var dueKm = dueMileage is not null && dueMileage <= vehicle.Vehicle.Mileage + margin.ConsumableNotifyKmBefore;
            var status = last is null ? "untracked" : dueDate || dueKm ? "due" : "ok";
            output.Add(new ConsumableStatusDto(config.Id, config.VehicleId, vehicle.Name, vehicle.Registration, config.Type, config.IntervalKm, config.IntervalMonths, last?.OccurredOn.ToString("yyyy-MM-dd"), last?.Mileage, nextDue?.ToString("yyyy-MM-dd"), dueMileage, vehicle.Vehicle.Mileage, status));
        }
        return Task.FromResult(ApiResult.Ok(output.OrderBy(c => c.Status == "due" ? 0 : c.Status == "untracked" ? 1 : 2).ThenBy(c => c.Registration).ThenBy(c => c.Type).ToArray()));
    }

    public async Task<ApiResult> SaveConsumableConfigAsync(int? userId, ConsumableConfigInput input, CancellationToken cancellationToken = default)
    {
        if (!Can(userId, "fleet.manage")) return ApiResult.Forbidden();
        if (string.IsNullOrWhiteSpace(input.Type) || input.Type.Length > 80 || input.IntervalKm < 0 || input.IntervalMonths < 0 || (input.IntervalKm == 0 && input.IntervalMonths == 0)) return ApiResult.BadRequest("Indiquez un consommable et un intervalle kilométrique ou mensuel.");
        if (await vehicles.FindAsync(input.VehicleId, cancellationToken) is null) return ApiResult.BadRequest("Véhicule introuvable.");
        var config = consumableConfigs.Query().FirstOrDefault(c => c.VehicleId == input.VehicleId && c.Type == input.Type.Trim());
        var before = config is null ? null : new { config.IntervalKm, config.IntervalMonths };
        if (config is null) { config = new ConsumableConfig { VehicleId = input.VehicleId, Type = input.Type.Trim() }; await consumableConfigs.AddAsync(config, cancellationToken); }
        config.IntervalKm = input.IntervalKm; config.IntervalMonths = input.IntervalMonths; config.UpdatedAt = DateTimeOffset.UtcNow;
        await AuditAsync(userId, before is null ? "created" : "updated", "consumable-config", config.Id == 0 ? $"{input.VehicleId}:{input.Type.Trim()}" : config.Id, before, input, cancellationToken);
        await consumableConfigs.SaveChangesAsync(cancellationToken); return ApiResult.Ok(new { config.Id });
    }

    public async Task<ApiResult> DeleteConsumableConfigAsync(int? userId, int id, CancellationToken cancellationToken = default)
    {
        if (!Can(userId, "fleet.manage")) return ApiResult.Forbidden();
        var config = await consumableConfigs.FindAsync(id, cancellationToken); if (config is null) return ApiResult.NotFound();
        await AuditAsync(userId, "deleted", "consumable-config", id, new { config.VehicleId, config.Type }, null, cancellationToken);
        consumableConfigs.Remove(config); await consumableConfigs.SaveChangesAsync(cancellationToken); return ApiResult.NoContent();
    }

    public Task<ApiResult> FleetAlertSettingsAsync(int? userId, CancellationToken cancellationToken = default)
    {
        if (!Can(userId, "fleet.view")) return Task.FromResult(ApiResult.Forbidden());
        var settings = alertSettings.Query().OrderBy(settings => settings.Id).FirstOrDefault() ?? new FleetAlertSettings();
        return Task.FromResult(ApiResult.Ok(new FleetAlertSettingsDto(settings.LicenseExpiryDays, settings.InsuranceExpiryDays, settings.InspectionExpiryDays, settings.MaintenanceNotifyDaysBefore, settings.ConsumableNotifyKmBefore, settings.ConsumableNotifyDaysBefore, settings.InactivityDays)));
    }

    public async Task<ApiResult> SaveFleetAlertSettingsAsync(int? userId, FleetAlertSettingsInput input, CancellationToken cancellationToken = default)
    {
        if (!Can(userId, "fleet.manage")) return ApiResult.Forbidden();
        static bool ValidThresholds(string value) => value.Split(',', StringSplitOptions.TrimEntries | StringSplitOptions.RemoveEmptyEntries).Length is > 0 and <= 10 && value.Split(',', StringSplitOptions.TrimEntries | StringSplitOptions.RemoveEmptyEntries).All(v => int.TryParse(v, out var n) && n is >= 0 and <= 365) && value.Split(',', StringSplitOptions.TrimEntries | StringSplitOptions.RemoveEmptyEntries).Distinct().Count() == value.Split(',', StringSplitOptions.TrimEntries | StringSplitOptions.RemoveEmptyEntries).Length;
        if (!ValidThresholds(input.LicenseExpiryDays) || !ValidThresholds(input.InsuranceExpiryDays) || !ValidThresholds(input.InspectionExpiryDays) || input.MaintenanceNotifyDaysBefore is < 0 or > 365 || input.ConsumableNotifyKmBefore is < 0 or > 100000 || input.ConsumableNotifyDaysBefore is < 0 or > 365 || input.InactivityDays is < 1 or > 365) return ApiResult.BadRequest("Vérifiez les seuils d’alerte et les valeurs entre leurs limites autorisées.");
        var settings = alertSettings.Query().OrderBy(settings => settings.Id).FirstOrDefault();
        var before = settings is null ? null : new { settings.LicenseExpiryDays, settings.InsuranceExpiryDays, settings.InspectionExpiryDays, settings.MaintenanceNotifyDaysBefore, settings.ConsumableNotifyKmBefore, settings.ConsumableNotifyDaysBefore, settings.InactivityDays };
        if (settings is null) { settings = new FleetAlertSettings { Id = 1 }; await alertSettings.AddAsync(settings, cancellationToken); }
        settings.LicenseExpiryDays = Normalize(input.LicenseExpiryDays); settings.InsuranceExpiryDays = Normalize(input.InsuranceExpiryDays); settings.InspectionExpiryDays = Normalize(input.InspectionExpiryDays); settings.MaintenanceNotifyDaysBefore = input.MaintenanceNotifyDaysBefore; settings.ConsumableNotifyKmBefore = input.ConsumableNotifyKmBefore; settings.ConsumableNotifyDaysBefore = input.ConsumableNotifyDaysBefore; settings.InactivityDays = input.InactivityDays; settings.UpdatedAt = DateTimeOffset.UtcNow;
        await AuditAsync(userId, before is null ? "created" : "updated", "fleet-alert-settings", 1, before, input, cancellationToken);
        await alertSettings.SaveChangesAsync(cancellationToken); return ApiResult.Ok(new FleetAlertSettingsDto(settings.LicenseExpiryDays, settings.InsuranceExpiryDays, settings.InspectionExpiryDays, settings.MaintenanceNotifyDaysBefore, settings.ConsumableNotifyKmBefore, settings.ConsumableNotifyDaysBefore, settings.InactivityDays));
        static string Normalize(string value) => string.Join(',', value.Split(',', StringSplitOptions.TrimEntries | StringSplitOptions.RemoveEmptyEntries).Select(int.Parse).OrderDescending());
    }

    public Task<ApiResult> AuditLogsAsync(int? userId, string? entityType, CancellationToken cancellationToken = default)
    {
        if (!Can(userId, "fleet.view")) return Task.FromResult(ApiResult.Forbidden());
        var source = auditLogs.Query(); if (!string.IsNullOrWhiteSpace(entityType) && entityType != "all") source = source.Where(log => log.EntityType == entityType);
        var output = source.ToList().OrderByDescending(log => log.OccurredAt).Take(500).Select(log => new AuditLogDto(log.Id, log.UserName, log.Action, log.EntityType, log.EntityId, log.BeforeJson, log.AfterJson, log.OccurredAt)).ToArray();
        return Task.FromResult(ApiResult.Ok(output));
    }

    public Task<ApiResult> SummaryAsync(
        int? userId,
        CancellationToken cancellationToken = default)
    {
        if (!Can(userId, "dashboard.view"))
            return Task.FromResult(ApiResult.Forbidden());

        var canViewVehicles = Can(userId, "vehicles.view");
        var canViewClients = Can(userId, "clients.view");
        var canViewContracts = Can(userId, "contracts.view");
        var canViewFleet = Can(userId, "fleet.view");

        var allVehicles = vehicles.Query().ToList();
        var allContracts = contracts.Query().ToList();
        var allClients = clients.Query().ToList();

        var now = DateOnly.FromDateTime(DateTime.UtcNow);

        var month = DateOnly.FromDateTime(DateTime.UtcNow)
            .AddDays(1 - DateTime.UtcNow.Day);

        var nextMonth = month.AddMonths(1);
        var revenue = allContracts
            .Where(contract =>
                contract.Status != "cancelled" &&
                contract.StartDate >= month &&
                contract.StartDate < nextMonth)
            .Sum(contract => contract.AmountPaid);

        var operationalVehicles = allVehicles.Count(vehicle =>
            vehicle.Status is "available" or "rented");
        var utilization = operationalVehicles == 0
            ? 0
            : Math.Round(allVehicles.Count(vehicle => vehicle.Status == "rented") * 100m / operationalVehicles, 1);
        decimal Balance(RentalContract contract) => Math.Max(0,
            contract.DailyRate * Math.Max(1, contract.EndDate.DayNumber - contract.StartDate.DayNumber + 1) +
            contract.Charges - contract.AmountPaid);
        var activeContracts = allContracts.Where(contract => contract.Status == "active").ToList();
        var clientsById = allClients.ToDictionary(client => client.Id, client => client.Name);
        var vehiclesById = allVehicles.ToDictionary(vehicle => vehicle.Id,
            vehicle => (Name: vehicle.Make + " " + vehicle.Model, vehicle.Registration));
        var recentContracts = allContracts
            .Where(contract => contract.Status != "cancelled")
            .OrderByDescending(contract => contract.CreatedAt)
            .Take(5)
            .Select(contract =>
            {
                var vehicle = vehiclesById.GetValueOrDefault(contract.VehicleId, (Name: "", Registration: ""));
                return new RentalRecentContractDto(
                    contract.Id,
                    contract.Number,
                    clientsById.GetValueOrDefault(contract.ClientId, "Client inconnu"),
                    vehicle.Name,
                    vehicle.Registration,
                    contract.StartDate.ToString("yyyy-MM-dd"),
                    contract.EndDate.ToString("yyyy-MM-dd"),
                    contract.AmountPaid,
                    contract.Status,
                    contract.CreatedAt);
            })
            .ToArray();
        var upcomingReturns = activeContracts
            .Where(contract => contract.EndDate <= now.AddDays(7))
            .OrderBy(contract => contract.EndDate)
            .Take(7)
            .Select(contract =>
            {
                var vehicle = vehiclesById.GetValueOrDefault(contract.VehicleId, (Name: "", Registration: ""));
                return new RentalUpcomingReturnDto(
                    contract.Id,
                    contract.Number,
                    clientsById.GetValueOrDefault(contract.ClientId, "Client inconnu"),
                    vehicle.Name,
                    vehicle.Registration,
                    contract.EndDate.ToString("yyyy-MM-dd"),
                    contract.EndDate < now);
            })
            .ToArray();

        var configuredAlerts = alertSettings.Query().OrderBy(settings => settings.Id).FirstOrDefault() ?? new FleetAlertSettings();
        var alertCount = BuildAlerts(
            allClients,
            allVehicles,
            records.Query().ToList(),
            now,
            configuredAlerts,
            fuelEntries.Query().ToList(),
            consumableConfigs.Query().ToList(),
            allContracts).Count;

        return Task.FromResult(ApiResult.Ok(
            new RentalSummaryDto(
                canViewVehicles ? allVehicles.Count : 0,
                canViewVehicles ? allVehicles.Count(vehicle => vehicle.Status == "available") : 0,
                canViewVehicles ? allVehicles.Count(vehicle => vehicle.Status == "rented") : 0,
                canViewClients ? allClients.Count : 0,
                canViewContracts ? allContracts.Count(contract => contract.Status == "active") : 0,
                canViewContracts ? allContracts.Count(contract => contract.Status == "draft") : 0,
                canViewContracts ? revenue : 0,
                canViewFleet ? alertCount : 0,
                canViewVehicles ? allVehicles.Count(vehicle => vehicle.Status == "maintenance") : 0,
                canViewContracts ? activeContracts.Count(contract => contract.EndDate == now) : 0,
                canViewContracts ? activeContracts.Count(contract => contract.EndDate < now) : 0,
                canViewContracts ? allContracts.Where(contract => contract.Status != "cancelled").Sum(Balance) : 0,
                canViewVehicles ? utilization : 0,
                canViewContracts ? recentContracts : Array.Empty<RentalRecentContractDto>(),
                canViewContracts ? upcomingReturns : Array.Empty<RentalUpcomingReturnDto>())));
    }

    public Task<ApiResult> AlertsAsync(
        int? userId,
        CancellationToken cancellationToken = default)
    {
        if (!Can(userId, "fleet.view"))
            return Task.FromResult(ApiResult.Forbidden());

        var alerts = BuildAlerts(
            clients.Query().ToList(),
            vehicles.Query().ToList(),
            records.Query().ToList(),
            DateOnly.FromDateTime(DateTime.UtcNow),
            alertSettings.Query().OrderBy(settings => settings.Id).FirstOrDefault() ?? new FleetAlertSettings(),
            fuelEntries.Query().ToList(),
            consumableConfigs.Query().ToList(),
            contracts.Query().ToList());

        return Task.FromResult(ApiResult.Ok(
            alerts.OrderBy(alert =>
                    alert.Severity == "critical" ? 0 :
                    alert.Severity == "warning" ? 1 : 2)
                .ThenBy(alert => alert.DueOn)
                .ToArray()));
    }

    public Task<ApiResult> ReportsAsync(int? userId, CancellationToken cancellationToken = default)
    {
        if (!Can(userId, "reports.view"))
            return Task.FromResult(ApiResult.Forbidden());

        var allContracts = contracts.Query()
            .Where(contract => contract.Status != "cancelled")
            .ToList();
        var clientsById = clients.Query()
            .ToDictionary(client => client.Id, client => client.Name);
        var vehiclesById = vehicles.Query()
            .ToDictionary(vehicle => vehicle.Id, vehicle => (Name: vehicle.Make + " " + vehicle.Model, Registration: vehicle.Registration));
        var today = DateOnly.FromDateTime(DateTime.UtcNow);
        var monthStart = new DateOnly(today.Year, today.Month, 1);
        decimal Due(RentalContract contract) => contract.DailyRate * Math.Max(1, contract.EndDate.DayNumber - contract.StartDate.DayNumber + 1) + contract.Charges;
        decimal Balance(RentalContract contract) => Math.Max(0, Due(contract) - contract.AmountPaid);

        var topClients = allContracts
            .GroupBy(contract => contract.ClientId)
            .Select(group => new RentalClientSummaryDto(
                group.Key,
                clientsById.GetValueOrDefault(group.Key, ""),
                group.Count(),
                group.Sum(contract => contract.AmountPaid),
                group.Sum(Balance)))
            .OrderByDescending(client => client.Paid)
            .Take(8)
            .ToArray();

        var vehicleActivity = allContracts
            .GroupBy(contract => contract.VehicleId)
            .Select(group =>
            {
                var vehicle = vehiclesById.GetValueOrDefault(group.Key, (Name: "", Registration: ""));
                return new RentalVehicleSummaryDto(group.Key, vehicle.Registration, vehicle.Name, group.Count(), group.Sum(contract => contract.AmountPaid), group.Sum(Balance));
            })
            .OrderByDescending(vehicle => vehicle.Paid)
            .Take(12)
            .ToArray();

        var outstandingContracts = allContracts
            .Where(contract => Balance(contract) > 0)
            .OrderByDescending(Balance)
            .Take(20)
            .Select(contract =>
            {
                var vehicle = vehiclesById.GetValueOrDefault(contract.VehicleId, (Name: "", Registration: ""));
                return ToContractDto(contract, clientsById.GetValueOrDefault(contract.ClientId, ""), vehicle.Name, vehicle.Registration);
            })
            .ToArray();

        var allVehicles = vehicles.Query().ToList();
        var allRecords = records.Query().ToList();
        var allFuelEntries = fuelEntries.Query().ToList();
        var vehicleCosts = allVehicles.Select(vehicle =>
        {
            var vehicleRecords = allRecords.Where(record => record.VehicleId == vehicle.Id).ToArray();
            var vehicleFuel = allFuelEntries.Where(entry => entry.VehicleId == vehicle.Id).ToArray();
            var vehicleContracts = allContracts.Where(contract => contract.VehicleId == vehicle.Id).ToArray();
            var maintenance = vehicleRecords.Where(record => record.Kind == "maintenance").Sum(record => record.Amount ?? 0);
            var insurance = vehicleRecords.Where(record => record.Kind == "insurance").Sum(record => record.Amount ?? 0);
            var consumables = vehicleRecords.Where(record => record.Kind == "consumable").Sum(record => record.Amount ?? 0);
            var fuelCost = vehicleFuel.Sum(entry => entry.Cost);
            var periodStart = today.AddDays(-364);
            var rentedDays = vehicleContracts.Sum(contract =>
            {
                var from = contract.StartDate < periodStart ? periodStart : contract.StartDate;
                var through = contract.ReturnedOn ?? (contract.EndDate < today ? contract.EndDate : today);
                if (through > today) through = today;
                return through < from ? 0 : through.DayNumber - from.DayNumber + 1;
            });
            var utilization = Math.Round(Math.Min(100m, rentedDays * 100m / 365m), 1);
            var revenue = vehicleContracts.Sum(contract => contract.AmountPaid);
            var totalCost = vehicle.PurchasePrice + maintenance + insurance + consumables + fuelCost;
            return new RentalVehicleCostSummaryDto(vehicle.Id, vehicle.Registration, vehicle.Make + " " + vehicle.Model, vehicle.PurchasePrice, maintenance, insurance, consumables, fuelCost, totalCost, revenue, revenue - totalCost, utilization);
        }).OrderByDescending(item => item.TotalCost).ToArray();

        var report = new RentalReportDto(
            allContracts.Where(contract => contract.StartDate >= monthStart).Sum(contract => contract.AmountPaid),
            allContracts.Sum(Balance),
            allContracts.Count(contract => contract.Status == "completed"),
            allContracts.Count(contract => Balance(contract) > 0),
            topClients,
            vehicleActivity,
            outstandingContracts,
            vehicleCosts,
            vehicleCosts.Sum(item => item.TotalCost));
        return Task.FromResult(ApiResult.Ok(report));
    }

    private static List<FleetAlertDto> BuildAlerts(
        List<RentalClient> clients,
        List<Vehicle> vehicles,
        List<FleetRecord> records,
        DateOnly today,
        FleetAlertSettings? settings = null,
        List<FuelEntry>? fuelEntries = null,
        List<ConsumableConfig>? consumableConfigs = null,
        List<RentalContract>? contracts = null)
    {
        var result = new List<FleetAlertDto>();
        settings ??= new FleetAlertSettings();
        var licenseDays = ParseThresholds(settings.LicenseExpiryDays);
        var insuranceDays = ParseThresholds(settings.InsuranceExpiryDays);
        var inspectionDays = ParseThresholds(settings.InspectionExpiryDays);

        foreach (var client in clients.Where(client =>
            client.DriverLicenseExpiresOn is not null &&
            client.DriverLicenseExpiresOn <= today.AddDays(licenseDays.DefaultIfEmpty(30).Max())))
        {
            result.Add(new FleetAlertDto(
                client.DriverLicenseExpiresOn < today
                    ? "critical" : "warning",
                "license",
                $"Permis à renouveler · {client.Name}",
                "Client",
                client.DriverLicenseExpiresOn!.Value.ToString("yyyy-MM-dd"),
                null,
                client.Id));
        }

        var names = vehicles.ToDictionary(
            vehicle => vehicle.Id,
            vehicle => (
                vehicle.Make + " " + vehicle.Model,
                vehicle.Registration));

        foreach (var record in records.Where(record =>
            record.DueOn is not null &&
            record.DueOn <= today.AddDays(record.Kind switch
            {
                "insurance" => insuranceDays.DefaultIfEmpty(30).Max(),
                "inspection" => inspectionDays.DefaultIfEmpty(30).Max(),
                "maintenance" => settings.MaintenanceNotifyDaysBefore,
                "consumable" => settings.ConsumableNotifyDaysBefore,
                _ => 30
            }) &&
            record.Status != "completed"))
        {
            var vehicle = names.GetValueOrDefault(
                record.VehicleId, ("", ""));

            result.Add(new FleetAlertDto(
                record.DueOn < today ? "critical" : "warning",
                record.Kind,
                record.Title,
                $"{vehicle.Item1} · {vehicle.Item2}",
                record.DueOn!.Value.ToString("yyyy-MM-dd"),
                record.Id,
                null));
        }

        foreach (var config in consumableConfigs ?? [])
        {
            var vehicle = vehicles.FirstOrDefault(v => v.Id == config.VehicleId);
            if (vehicle is null) continue;
            var latest = records.Where(record => record.VehicleId == config.VehicleId && record.Kind == "consumable" && record.Status == "completed" && string.Equals(record.Title, config.Type, StringComparison.OrdinalIgnoreCase)).OrderByDescending(record => record.OccurredOn).FirstOrDefault();
            if (latest is null) continue;
            var dueMileage = latest.Mileage is { } mileage && config.IntervalKm > 0 ? mileage + config.IntervalKm : (long?)null;
            var dueDate = config.IntervalMonths > 0 ? latest.OccurredOn.AddMonths(config.IntervalMonths) : (DateOnly?)null;
            var dueByMileage = dueMileage is not null && dueMileage <= vehicle.Mileage + settings.ConsumableNotifyKmBefore;
            var dueByDate = dueDate is not null && dueDate <= today.AddDays(settings.ConsumableNotifyDaysBefore);
            if (!dueByMileage && !dueByDate) continue;
            var overdue = dueMileage is not null && dueMileage < vehicle.Mileage || dueDate is not null && dueDate < today;
            result.Add(new FleetAlertDto(overdue ? "critical" : "warning", "consumable", $"Consommable à remplacer · {config.Type}", $"{vehicle.Make} {vehicle.Model} · {vehicle.Registration}", dueDate?.ToString("yyyy-MM-dd") ?? $"{dueMileage:N0} km", null, null));
        }

        foreach (var vehicle in vehicles)
        {
            var activityDates = records.Where(record => record.VehicleId == vehicle.Id).Select(record => record.OccurredOn)
                .Concat((fuelEntries ?? []).Where(entry => entry.VehicleId == vehicle.Id).Select(entry => entry.OccurredOn))
                .Concat((contracts ?? []).Where(contract => contract.VehicleId == vehicle.Id && contract.Status != "cancelled").Select(contract => contract.Status == "active" ? today : contract.ReturnedOn ?? contract.StartDate))
                .ToArray();
            if (activityDates.Length == 0) continue;
            var lastActivity = activityDates.Max();
            if (lastActivity < today.AddDays(-settings.InactivityDays))
                result.Add(new FleetAlertDto("warning", "inactivity", $"Véhicule sans activité depuis {today.DayNumber - lastActivity.DayNumber} jours", $"{vehicle.Make} {vehicle.Model} · {vehicle.Registration}", lastActivity.ToString("yyyy-MM-dd"), null, null));
        }

        return result;
    }

    private static int[] ParseThresholds(string value) => value.Split(',', StringSplitOptions.TrimEntries | StringSplitOptions.RemoveEmptyEntries).Select(item => int.TryParse(item, out var days) ? days : 30).Where(days => days >= 0).Distinct().OrderDescending().ToArray();

    private static readonly (string Type, int Km, int Months)[] DefaultConsumables =
    [
        ("OilChange", 10000, 12), ("OilFilter", 10000, 12), ("AirFilter", 20000, 24),
        ("FuelFilter", 30000, 24), ("CabinFilter", 20000, 12), ("FrontBrakes", 40000, 0),
        ("RearBrakes", 60000, 0), ("FrontTires", 50000, 48), ("RearTires", 50000, 48), ("Battery", 0, 36)
    ];

    private static bool ParseOptionalDate(
        string? value, out DateOnly? parsed)
    {
        parsed = null;

        if (string.IsNullOrWhiteSpace(value))
            return true;

        if (!DateOnly.TryParse(value, out var date))
            return false;

        parsed = date;
        return true;
    }

    private static VehicleDto ToDto(Vehicle v) =>
        new(
            v.Id,
            v.Registration,
            v.Make,
            v.Model,
            v.Year,
            v.Category,
            v.Fuel,
            v.Transmission,
            v.Color,
            v.Seats,
            v.DailyRate,
            v.PurchasePrice,
            v.Mileage,
            v.Status,
            v.Notes,
            v.UpdatedAt,
            v.ThumbnailData ?? v.ImageData);

    private static bool IsValidVehicleImage(string? data, int maximumLength)
    {
        if (data is null) return true;
        if (data.Length > maximumLength) return false;
        var separator = data.IndexOf(",", StringComparison.Ordinal);
        if (separator < 0 || !data.StartsWith("data:image/", StringComparison.OrdinalIgnoreCase) ||
            !data[..separator].EndsWith(";base64", StringComparison.OrdinalIgnoreCase)) return false;
        var mimeType = data["data:".Length..separator].Split(';')[0];
        if (mimeType is not ("image/jpeg" or "image/png" or "image/webp")) return false;
        try { _ = Convert.FromBase64String(data[(separator + 1)..]); return true; }
        catch (FormatException) { return false; }
    }

    private static RentalContractDto ToContractDto(
        RentalContract c,
        string client,
        string vehicle,
        string registration)
    {
        var days = Math.Max(
            1,
            c.EndDate.DayNumber - c.StartDate.DayNumber + 1);

        return new(
            c.Id,
            c.Number,
            c.ClientId,
            client,
            c.VehicleId,
            vehicle,
            registration,
            c.StartDate.ToString("yyyy-MM-dd"),
            c.EndDate.ToString("yyyy-MM-dd"),
            c.ReturnedOn?.ToString("yyyy-MM-dd"),
            c.MileageOut,
            c.MileageIn,
            c.MileageIn is null ? null : c.MileageIn - c.MileageOut,
            c.DailyRate,
            days,
            c.Charges,
            c.Deposit,
            c.AmountPaid,
            Math.Max(0, c.DailyRate * days + c.Charges - c.AmountPaid),
            c.PaymentMethod,
            c.Status,
            c.Notes);
    }

    // Unnamed tuple: Item1 = vehicle name, Item2 = registration.
    private static FleetRecordDto ToRecordDto(
        FleetRecord r,
        (string, string) vehicle) =>
        new(
            r.Id,
            r.VehicleId,
            vehicle.Item1,
            vehicle.Item2,
            r.Kind,
            r.Title,
            r.OccurredOn.ToString("yyyy-MM-dd"),
            r.DueOn?.ToString("yyyy-MM-dd"),
            r.Mileage,
            r.Amount,
            r.Status,
            r.Provider,
            r.Reference,
            r.Notes);
}
