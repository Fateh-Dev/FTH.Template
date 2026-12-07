using TemplateApp.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using TemplateApp.Domain.Repositories;

namespace TemplateApp.EntityFrameworkCore;

public sealed class AppDb(DbContextOptions<AppDb> options) : DbContext(options)
{
    public DbSet<AppUser> Users => Set<AppUser>();
    public DbSet<AppRole> Roles => Set<AppRole>();
    public DbSet<RolePermission> RolePermissions => Set<RolePermission>();
    public DbSet<Employee> Employees => Set<Employee>();
    public DbSet<LeaveRequest> LeaveRequests => Set<LeaveRequest>();
    public DbSet<ArchiveEntry> ArchiveEntries => Set<ArchiveEntry>();
    public DbSet<ArchiveShare> ArchiveShares => Set<ArchiveShare>();
    public DbSet<DirectMessage> DirectMessages => Set<DirectMessage>();
    public DbSet<LocalEmail> LocalEmails => Set<LocalEmail>();
    public DbSet<Vehicle> Vehicles => Set<Vehicle>();
    public DbSet<RentalClient> RentalClients => Set<RentalClient>();
    public DbSet<RentalContract> RentalContracts => Set<RentalContract>();
    public DbSet<FleetRecord> FleetRecords => Set<FleetRecord>();
    public DbSet<FuelEntry> FuelEntries => Set<FuelEntry>();
    public DbSet<ConsumableConfig> ConsumableConfigs => Set<ConsumableConfig>();
    public DbSet<FleetAlertSettings> FleetAlertSettings => Set<FleetAlertSettings>();
    public DbSet<AuditLog> AuditLogs => Set<AuditLog>();

    protected override void OnModelCreating(ModelBuilder model)
    {
        model.Entity<AppUser>().HasIndex(user => user.Email).IsUnique();
        model.Entity<AppRole>().HasIndex(role => role.Name).IsUnique();
        model.Entity<RolePermission>().HasKey(permission => new { permission.RoleId, permission.Key });
        model.Entity<AppRole>().HasMany(role => role.Permissions).WithOne().HasForeignKey(permission => permission.RoleId).OnDelete(DeleteBehavior.Cascade);
        model.Entity<AppUser>().HasOne(user => user.Role).WithMany().HasForeignKey(user => user.RoleId);
        model.Entity<LeaveRequest>().HasOne(request => request.Employee).WithMany().HasForeignKey(request => request.EmployeeId).OnDelete(DeleteBehavior.Cascade);
        model.Entity<ArchiveEntry>().HasIndex(entry => entry.OwnerId);
        model.Entity<ArchiveShare>().HasKey(share => new { share.ArchiveEntryId, share.UserId });
        model.Entity<ArchiveShare>().HasIndex(share => share.UserId);
        model.Entity<ArchiveShare>().HasOne<ArchiveEntry>().WithMany().HasForeignKey(share => share.ArchiveEntryId).OnDelete(DeleteBehavior.Cascade);
        model.Entity<ArchiveShare>().HasOne<AppUser>().WithMany().HasForeignKey(share => share.UserId).OnDelete(DeleteBehavior.Cascade);
        model.Entity<DirectMessage>().HasIndex(message => new { message.SenderId, message.RecipientId, message.SentAt });
        model.Entity<DirectMessage>().HasOne<AppUser>().WithMany().HasForeignKey(message => message.SenderId).OnDelete(DeleteBehavior.Cascade);
        model.Entity<DirectMessage>().HasOne<AppUser>().WithMany().HasForeignKey(message => message.RecipientId).OnDelete(DeleteBehavior.Cascade);
        model.Entity<LocalEmail>().HasOne<AppUser>().WithMany().HasForeignKey(email => email.SenderId).OnDelete(DeleteBehavior.Cascade);
        model.Entity<LocalEmail>().HasOne<AppUser>().WithMany().HasForeignKey(email => email.RecipientId).OnDelete(DeleteBehavior.Cascade);
        model.Entity<Vehicle>().HasIndex(vehicle => vehicle.Registration).IsUnique();
        model.Entity<RentalClient>().HasIndex(client => client.Email);
        model.Entity<RentalClient>().HasIndex(client => client.DriverLicenseExpiresOn);
        model.Entity<RentalContract>().HasIndex(contract => contract.Number).IsUnique();
        model.Entity<RentalContract>().HasIndex(contract => new { contract.VehicleId, contract.Status, contract.StartDate, contract.EndDate });
        model.Entity<RentalContract>().HasOne<Vehicle>().WithMany().HasForeignKey(contract => contract.VehicleId).OnDelete(DeleteBehavior.Restrict);
        model.Entity<RentalContract>().HasOne<RentalClient>().WithMany().HasForeignKey(contract => contract.ClientId).OnDelete(DeleteBehavior.Restrict);
        model.Entity<FleetRecord>().HasIndex(record => new { record.VehicleId, record.Kind, record.DueOn });
        model.Entity<FleetRecord>().HasOne<Vehicle>().WithMany().HasForeignKey(record => record.VehicleId).OnDelete(DeleteBehavior.Cascade);
        model.Entity<FuelEntry>().HasIndex(entry => new { entry.VehicleId, entry.OccurredOn, entry.Odometer });
        model.Entity<FuelEntry>().HasOne<Vehicle>().WithMany().HasForeignKey(entry => entry.VehicleId).OnDelete(DeleteBehavior.Cascade);
        model.Entity<ConsumableConfig>().HasIndex(config => new { config.VehicleId, config.Type }).IsUnique();
        model.Entity<ConsumableConfig>().HasOne<Vehicle>().WithMany().HasForeignKey(config => config.VehicleId).OnDelete(DeleteBehavior.Cascade);
        model.Entity<FleetAlertSettings>().HasKey(settings => settings.Id);
        model.Entity<AuditLog>().HasIndex(log => log.OccurredAt);
        model.Entity<AuditLog>().HasIndex(log => new { log.EntityType, log.EntityId });
    }
}

public sealed class EfRepository<TEntity>(AppDb db) : IRepository<TEntity> where TEntity : class
{
    public IQueryable<TEntity> Query() => db.Set<TEntity>();
    public ValueTask<TEntity?> FindAsync(object key, CancellationToken cancellationToken = default) => db.Set<TEntity>().FindAsync([key], cancellationToken);
    public async Task AddAsync(TEntity entity, CancellationToken cancellationToken = default) => await db.Set<TEntity>().AddAsync(entity, cancellationToken);
    public void Remove(TEntity entity) => db.Set<TEntity>().Remove(entity);
    public Task SaveChangesAsync(CancellationToken cancellationToken = default) => db.SaveChangesAsync(cancellationToken);
}
