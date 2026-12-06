
using TemplateApp.Application.Contracts.Dtos;
using TemplateApp.Application.Contracts.Services;
using TemplateApp.Domain.Entities;
using TemplateApp.Domain.Repositories;

namespace TemplateApp.Application.Services;

public sealed class RentalManagementService(
    IRepository<AppUser> users,
    IRepository<RolePermission> rolePermissions,
    IRepository<Vehicle> vehicles,
    IRepository<RentalClient> clients,
    IRepository<RentalContract> contracts,
    IRepository<FleetRecord> records) : IRentalManagementService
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

        var registration = input.Registration.Trim().ToUpperInvariant();

        if (vehicles.Query().Any(vehicle =>
            vehicle.Registration == registration && vehicle.Id != id))
            return ApiResult.Conflict(
                "Cette immatriculation est déjà utilisée.");

        var entity = id is null
            ? new Vehicle { CreatedAt = DateTimeOffset.UtcNow }
            : await vehicles.FindAsync(id.Value, cancellationToken);

        if (entity is null) return ApiResult.NotFound();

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

        entity.Status = input.Status is "available" or "maintenance" or "inactive"
            ? input.Status : "available";

        entity.Notes = input.Notes?.Trim();
        entity.UpdatedAt = DateTimeOffset.UtcNow;

        if (id is null)
            await vehicles.AddAsync(entity, cancellationToken);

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

        if (vehicle.Status is "maintenance" or "inactive")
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
        vehicle.Status = "available";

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

        contracts.Remove(contract);
        await contracts.SaveChangesAsync(cancellationToken);
        return ApiResult.NoContent();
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

        records.Remove(entity);
        await records.SaveChangesAsync(cancellationToken);
        return ApiResult.NoContent();
    }

    public Task<ApiResult> SummaryAsync(
        int? userId,
        CancellationToken cancellationToken = default)
    {
        if (!Can(userId, "dashboard.view"))
            return Task.FromResult(ApiResult.Forbidden());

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

        var alertCount = BuildAlerts(
            allClients,
            allVehicles,
            records.Query().ToList(),
            now).Count;

        return Task.FromResult(ApiResult.Ok(
            new RentalSummaryDto(
                allVehicles.Count,
                allVehicles.Count(vehicle => vehicle.Status == "available"),
                allVehicles.Count(vehicle => vehicle.Status == "rented"),
                allClients.Count,
                allContracts.Count(contract => contract.Status == "active"),
                allContracts.Count(contract => contract.Status == "draft"),
                revenue,
                alertCount,
                allVehicles.Count(vehicle => vehicle.Status == "maintenance"),
                activeContracts.Count(contract => contract.EndDate == now),
                activeContracts.Count(contract => contract.EndDate < now),
                allContracts.Where(contract => contract.Status != "cancelled").Sum(Balance),
                utilization,
                recentContracts,
                upcomingReturns)));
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
            DateOnly.FromDateTime(DateTime.UtcNow));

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

        var report = new RentalReportDto(
            allContracts.Where(contract => contract.StartDate >= monthStart).Sum(contract => contract.AmountPaid),
            allContracts.Sum(Balance),
            allContracts.Count(contract => contract.Status == "completed"),
            allContracts.Count(contract => Balance(contract) > 0),
            topClients,
            vehicleActivity,
            outstandingContracts);
        return Task.FromResult(ApiResult.Ok(report));
    }

    private static List<FleetAlertDto> BuildAlerts(
        List<RentalClient> clients,
        List<Vehicle> vehicles,
        List<FleetRecord> records,
        DateOnly today)
    {
        var result = new List<FleetAlertDto>();

        foreach (var client in clients.Where(client =>
            client.DriverLicenseExpiresOn is not null &&
            client.DriverLicenseExpiresOn <= today.AddDays(30)))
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
            record.DueOn <= today.AddDays(30) &&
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

        return result;
    }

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
            v.UpdatedAt);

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
