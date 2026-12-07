using TemplateApp.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Infrastructure;
using Microsoft.EntityFrameworkCore.Migrations;

namespace TemplateApp.EntityFrameworkCore.Migrations;

[DbContext(typeof(AppDb))]
public sealed class AppDbModelSnapshot : ModelSnapshot
{
    protected override void BuildModel(ModelBuilder modelBuilder)
    {
        modelBuilder.HasAnnotation("ProductVersion", "10.0.15")
            .HasAnnotation("Relational:MaxIdentifierLength", 64);

        modelBuilder.Entity<AppRole>(entity =>
        {
            entity.Property(role => role.Id).ValueGeneratedOnAdd().HasColumnType("INTEGER").HasAnnotation("Sqlite:Autoincrement", true);
            entity.Property(role => role.Description).IsRequired().HasColumnType("TEXT");
            entity.Property(role => role.Name).IsRequired().HasColumnType("TEXT");
            entity.HasKey(role => role.Id);
            entity.HasIndex(role => role.Name).IsUnique();
            entity.ToTable("Roles");
        });

        modelBuilder.Entity<Employee>(entity =>
        {
            entity.Property(employee => employee.Id).ValueGeneratedOnAdd().HasColumnType("INTEGER").HasAnnotation("Sqlite:Autoincrement", true);
            entity.Property(employee => employee.Contract).IsRequired().HasColumnType("TEXT");
            entity.Property(employee => employee.Department).IsRequired().HasColumnType("TEXT");
            entity.Property(employee => employee.Name).IsRequired().HasColumnType("TEXT");
            entity.Property(employee => employee.Status).IsRequired().HasColumnType("TEXT");
            entity.Property(employee => employee.Title).IsRequired().HasColumnType("TEXT");
            entity.Property(employee => employee.UpdatedAt).IsRequired().HasColumnType("TEXT");
            entity.HasKey(employee => employee.Id);
            entity.ToTable("Employees");
        });

        modelBuilder.Entity<AppUser>(entity =>
        {
            entity.Property(user => user.Id).ValueGeneratedOnAdd().HasColumnType("INTEGER").HasAnnotation("Sqlite:Autoincrement", true);
            entity.Property(user => user.Email).IsRequired().HasColumnType("TEXT");
            entity.Property(user => user.IsActive).HasColumnType("INTEGER");
            entity.Property(user => user.Name).IsRequired().HasColumnType("TEXT");
            entity.Property(user => user.PasswordHash).IsRequired().HasColumnType("TEXT");
            entity.Property(user => user.Phone).HasColumnType("TEXT");
            entity.Property(user => user.RoleId).HasColumnType("INTEGER");
            entity.HasKey(user => user.Id);
            entity.HasIndex(user => user.Email).IsUnique();
            entity.HasIndex(user => user.RoleId);
            entity.ToTable("Users");
            entity.HasOne(user => user.Role).WithMany().HasForeignKey(user => user.RoleId).OnDelete(DeleteBehavior.Cascade).IsRequired();
            entity.Navigation(user => user.Role);
        });

        modelBuilder.Entity<RolePermission>(entity =>
        {
            entity.Property(permission => permission.Key).IsRequired().HasColumnType("TEXT");
            entity.Property(permission => permission.RoleId).HasColumnType("INTEGER");
            entity.HasKey(permission => new { permission.RoleId, permission.Key });
            entity.ToTable("RolePermissions");
            entity.HasOne<AppRole>().WithMany(role => role.Permissions).HasForeignKey(permission => permission.RoleId).OnDelete(DeleteBehavior.Cascade).IsRequired();
        });

        modelBuilder.Entity<Vehicle>(entity =>
        {
            entity.Property(vehicle => vehicle.Id).ValueGeneratedOnAdd().HasColumnType("INTEGER").HasAnnotation("Sqlite:Autoincrement", true);
            entity.Property(vehicle => vehicle.Registration).IsRequired().HasColumnType("TEXT");
            entity.Property(vehicle => vehicle.Make).IsRequired().HasColumnType("TEXT");
            entity.Property(vehicle => vehicle.Model).IsRequired().HasColumnType("TEXT");
            entity.Property(vehicle => vehicle.Year).HasColumnType("INTEGER");
            entity.Property(vehicle => vehicle.Category).IsRequired().HasColumnType("TEXT");
            entity.Property(vehicle => vehicle.Fuel).IsRequired().HasColumnType("TEXT");
            entity.Property(vehicle => vehicle.Transmission).IsRequired().HasColumnType("TEXT");
            entity.Property(vehicle => vehicle.Color).IsRequired().HasColumnType("TEXT");
            entity.Property(vehicle => vehicle.Seats).HasColumnType("INTEGER");
            entity.Property(vehicle => vehicle.DailyRate).HasColumnType("TEXT");
            entity.Property(vehicle => vehicle.PurchasePrice).HasColumnType("TEXT");
            entity.Property(vehicle => vehicle.Mileage).HasColumnType("INTEGER");
            entity.Property(vehicle => vehicle.Status).IsRequired().HasColumnType("TEXT");
            entity.Property(vehicle => vehicle.Notes).HasColumnType("TEXT");
            entity.Property(vehicle => vehicle.ImageData).HasColumnType("TEXT");
            entity.Property(vehicle => vehicle.ThumbnailData).HasColumnType("TEXT");
            entity.Property(vehicle => vehicle.CreatedAt).IsRequired().HasColumnType("TEXT");
            entity.Property(vehicle => vehicle.UpdatedAt).IsRequired().HasColumnType("TEXT");
            entity.HasKey(vehicle => vehicle.Id);
            entity.HasIndex(vehicle => vehicle.Registration).IsUnique();
            entity.ToTable("Vehicles");
        });

        modelBuilder.Entity<RentalClient>(entity =>
        {
            entity.Property(client => client.Id).ValueGeneratedOnAdd().HasColumnType("INTEGER").HasAnnotation("Sqlite:Autoincrement", true);
            entity.Property(client => client.Name).IsRequired().HasColumnType("TEXT");
            entity.Property(client => client.Email).IsRequired().HasColumnType("TEXT");
            entity.Property(client => client.Phone).IsRequired().HasColumnType("TEXT");
            entity.Property(client => client.Address).HasColumnType("TEXT");
            entity.Property(client => client.NationalId).HasColumnType("TEXT");
            entity.Property(client => client.DriverLicenseNumber).HasColumnType("TEXT");
            entity.Property(client => client.DriverLicenseExpiresOn).HasColumnType("TEXT");
            entity.Property(client => client.Notes).HasColumnType("TEXT");
            entity.Property(client => client.CreatedAt).IsRequired().HasColumnType("TEXT");
            entity.HasKey(client => client.Id);
            entity.HasIndex(client => client.Email);
            entity.HasIndex(client => client.DriverLicenseExpiresOn);
            entity.ToTable("RentalClients");
        });

        modelBuilder.Entity<RentalContract>(entity =>
        {
            entity.Property(contract => contract.Id).ValueGeneratedOnAdd().HasColumnType("INTEGER").HasAnnotation("Sqlite:Autoincrement", true);
            entity.Property(contract => contract.Number).IsRequired().HasColumnType("TEXT");
            entity.Property(contract => contract.ClientId).HasColumnType("INTEGER");
            entity.Property(contract => contract.VehicleId).HasColumnType("INTEGER");
            entity.Property(contract => contract.StartDate).IsRequired().HasColumnType("TEXT");
            entity.Property(contract => contract.EndDate).IsRequired().HasColumnType("TEXT");
            entity.Property(contract => contract.ReturnedOn).HasColumnType("TEXT");
            entity.Property(contract => contract.MileageOut).HasColumnType("INTEGER");
            entity.Property(contract => contract.MileageIn).HasColumnType("INTEGER");
            entity.Property(contract => contract.DailyRate).HasColumnType("TEXT");
            entity.Property(contract => contract.Charges).HasColumnType("TEXT");
            entity.Property(contract => contract.Deposit).HasColumnType("TEXT");
            entity.Property(contract => contract.AmountPaid).HasColumnType("TEXT");
            entity.Property(contract => contract.PaymentMethod).IsRequired().HasColumnType("TEXT");
            entity.Property(contract => contract.Status).IsRequired().HasColumnType("TEXT");
            entity.Property(contract => contract.Notes).HasColumnType("TEXT");
            entity.Property(contract => contract.CreatedAt).IsRequired().HasColumnType("TEXT");
            entity.Property(contract => contract.UpdatedAt).IsRequired().HasColumnType("TEXT");
            entity.HasKey(contract => contract.Id);
            entity.HasIndex(contract => contract.Number).IsUnique();
            entity.HasIndex(contract => new { contract.VehicleId, contract.Status, contract.StartDate, contract.EndDate });
            entity.ToTable("RentalContracts");
            entity.HasOne<RentalClient>().WithMany().HasForeignKey(contract => contract.ClientId).OnDelete(DeleteBehavior.Restrict).IsRequired();
            entity.HasOne<Vehicle>().WithMany().HasForeignKey(contract => contract.VehicleId).OnDelete(DeleteBehavior.Restrict).IsRequired();
        });

        modelBuilder.Entity<FleetRecord>(entity =>
        {
            entity.Property(record => record.Id).ValueGeneratedOnAdd().HasColumnType("INTEGER").HasAnnotation("Sqlite:Autoincrement", true);
            entity.Property(record => record.VehicleId).HasColumnType("INTEGER");
            entity.Property(record => record.Kind).IsRequired().HasColumnType("TEXT");
            entity.Property(record => record.Title).IsRequired().HasColumnType("TEXT");
            entity.Property(record => record.OccurredOn).IsRequired().HasColumnType("TEXT");
            entity.Property(record => record.DueOn).HasColumnType("TEXT");
            entity.Property(record => record.Mileage).HasColumnType("INTEGER");
            entity.Property(record => record.Amount).HasColumnType("TEXT");
            entity.Property(record => record.Status).IsRequired().HasColumnType("TEXT");
            entity.Property(record => record.Provider).HasColumnType("TEXT");
            entity.Property(record => record.Reference).HasColumnType("TEXT");
            entity.Property(record => record.Notes).HasColumnType("TEXT");
            entity.Property(record => record.CreatedAt).IsRequired().HasColumnType("TEXT");
            entity.HasKey(record => record.Id);
            entity.HasIndex(record => new { record.VehicleId, record.Kind, record.DueOn });
            entity.ToTable("FleetRecords");
            entity.HasOne<Vehicle>().WithMany().HasForeignKey(record => record.VehicleId).OnDelete(DeleteBehavior.Cascade).IsRequired();
        });

        modelBuilder.Entity<FuelEntry>(entity =>
        {
            entity.Property(entry => entry.Id).ValueGeneratedOnAdd().HasColumnType("INTEGER").HasAnnotation("Sqlite:Autoincrement", true);
            entity.Property(entry => entry.VehicleId).HasColumnType("INTEGER");
            entity.Property(entry => entry.OccurredOn).IsRequired().HasColumnType("TEXT");
            entity.Property(entry => entry.Odometer).HasColumnType("INTEGER");
            entity.Property(entry => entry.Liters).IsRequired().HasColumnType("TEXT");
            entity.Property(entry => entry.Cost).IsRequired().HasColumnType("TEXT");
            entity.Property(entry => entry.IsFullTank).HasColumnType("INTEGER");
            entity.Property(entry => entry.Station).HasColumnType("TEXT");
            entity.Property(entry => entry.Notes).HasColumnType("TEXT");
            entity.Property(entry => entry.CreatedAt).IsRequired().HasColumnType("TEXT");
            entity.HasKey(entry => entry.Id);
            entity.HasIndex(entry => new { entry.VehicleId, entry.OccurredOn, entry.Odometer });
            entity.ToTable("FuelEntries");
            entity.HasOne<Vehicle>().WithMany().HasForeignKey(entry => entry.VehicleId).OnDelete(DeleteBehavior.Cascade).IsRequired();
        });

        modelBuilder.Entity<ConsumableConfig>(entity =>
        {
            entity.Property(config => config.Id).ValueGeneratedOnAdd().HasColumnType("INTEGER").HasAnnotation("Sqlite:Autoincrement", true);
            entity.Property(config => config.VehicleId).HasColumnType("INTEGER");
            entity.Property(config => config.Type).IsRequired().HasColumnType("TEXT");
            entity.Property(config => config.IntervalKm).HasColumnType("INTEGER");
            entity.Property(config => config.IntervalMonths).HasColumnType("INTEGER");
            entity.Property(config => config.UpdatedAt).IsRequired().HasColumnType("TEXT");
            entity.HasKey(config => config.Id);
            entity.HasIndex(config => new { config.VehicleId, config.Type }).IsUnique();
            entity.ToTable("ConsumableConfigs");
            entity.HasOne<Vehicle>().WithMany().HasForeignKey(config => config.VehicleId).OnDelete(DeleteBehavior.Cascade).IsRequired();
        });

        modelBuilder.Entity<FleetAlertSettings>(entity =>
        {
            entity.Property(settings => settings.Id).ValueGeneratedNever().HasColumnType("INTEGER");
            entity.Property(settings => settings.LicenseExpiryDays).IsRequired().HasColumnType("TEXT");
            entity.Property(settings => settings.InsuranceExpiryDays).IsRequired().HasColumnType("TEXT");
            entity.Property(settings => settings.InspectionExpiryDays).IsRequired().HasColumnType("TEXT");
            entity.Property(settings => settings.MaintenanceNotifyDaysBefore).HasColumnType("INTEGER");
            entity.Property(settings => settings.ConsumableNotifyKmBefore).HasColumnType("INTEGER");
            entity.Property(settings => settings.ConsumableNotifyDaysBefore).HasColumnType("INTEGER");
            entity.Property(settings => settings.InactivityDays).HasColumnType("INTEGER");
            entity.Property(settings => settings.UpdatedAt).IsRequired().HasColumnType("TEXT");
            entity.HasKey(settings => settings.Id);
            entity.ToTable("FleetAlertSettings");
        });

        modelBuilder.Entity<AuditLog>(entity =>
        {
            entity.Property(log => log.Id).ValueGeneratedOnAdd().HasColumnType("INTEGER").HasAnnotation("Sqlite:Autoincrement", true);
            entity.Property(log => log.UserId).HasColumnType("INTEGER");
            entity.Property(log => log.UserName).IsRequired().HasColumnType("TEXT");
            entity.Property(log => log.Action).IsRequired().HasColumnType("TEXT");
            entity.Property(log => log.EntityType).IsRequired().HasColumnType("TEXT");
            entity.Property(log => log.EntityId).IsRequired().HasColumnType("TEXT");
            entity.Property(log => log.BeforeJson).HasColumnType("TEXT");
            entity.Property(log => log.AfterJson).HasColumnType("TEXT");
            entity.Property(log => log.OccurredAt).IsRequired().HasColumnType("TEXT");
            entity.HasKey(log => log.Id);
            entity.HasIndex(log => log.OccurredAt);
            entity.HasIndex(log => new { log.EntityType, log.EntityId });
            entity.ToTable("AuditLogs");
        });

        modelBuilder.Entity<LeaveRequest>(entity =>
        {
            entity.Property(request => request.Id).ValueGeneratedOnAdd().HasColumnType("INTEGER").HasAnnotation("Sqlite:Autoincrement", true);
            entity.Property(request => request.CreatedAt).IsRequired().HasColumnType("TEXT");
            entity.Property(request => request.DecisionNote).HasColumnType("TEXT");
            entity.Property(request => request.EmployeeId).HasColumnType("INTEGER");
            entity.Property(request => request.EndDate).IsRequired().HasColumnType("TEXT");
            entity.Property(request => request.Reason).IsRequired().HasColumnType("TEXT");
            entity.Property(request => request.StartDate).IsRequired().HasColumnType("TEXT");
            entity.Property(request => request.Status).IsRequired().HasColumnType("TEXT");
            entity.HasKey(request => request.Id);
            entity.HasIndex(request => request.EmployeeId);
            entity.ToTable("LeaveRequests");
            entity.HasOne(request => request.Employee).WithMany().HasForeignKey(request => request.EmployeeId).OnDelete(DeleteBehavior.Cascade).IsRequired();
            entity.Navigation(request => request.Employee);
        });

        modelBuilder.Entity<ArchiveEntry>(entity =>
        {
            entity.Property(entry => entry.Id).HasColumnType("TEXT");
            entity.Property(entry => entry.Added).HasColumnType("INTEGER");
            entity.Property(entry => entry.Content).IsRequired().HasColumnType("BLOB");
            entity.Property(entry => entry.Favorite).HasColumnType("INTEGER");
            entity.Property(entry => entry.Kind).IsRequired().HasColumnType("TEXT");
            entity.Property(entry => entry.Modified).HasColumnType("INTEGER");
            entity.Property(entry => entry.Name).IsRequired().HasColumnType("TEXT");
            entity.Property(entry => entry.OwnerId).HasColumnType("INTEGER");
            entity.Property(entry => entry.Size).HasColumnType("INTEGER");
            entity.Property(entry => entry.Type).IsRequired().HasColumnType("TEXT");
            entity.HasKey(entry => entry.Id);
            entity.HasIndex(entry => entry.OwnerId);
            entity.ToTable("ArchiveEntries");
        });

        modelBuilder.Entity<ArchiveShare>(entity =>
        {
            entity.Property(share => share.ArchiveEntryId).HasColumnType("TEXT");
            entity.Property(share => share.SharedAt).IsRequired().HasColumnType("TEXT");
            entity.Property(share => share.UserId).HasColumnType("INTEGER");
            entity.HasKey(share => new { share.ArchiveEntryId, share.UserId });
            entity.HasIndex(share => share.UserId);
            entity.ToTable("ArchiveShares");
            entity.HasOne<ArchiveEntry>().WithMany().HasForeignKey(share => share.ArchiveEntryId).OnDelete(DeleteBehavior.Cascade).IsRequired();
            entity.HasOne<AppUser>().WithMany().HasForeignKey(share => share.UserId).OnDelete(DeleteBehavior.Cascade).IsRequired();
        });

        modelBuilder.Entity<DirectMessage>(entity =>
        {
            entity.Property(message => message.Id).ValueGeneratedOnAdd().HasColumnType("INTEGER").HasAnnotation("Sqlite:Autoincrement", true);
            entity.Property(message => message.AttachmentContent).HasColumnType("BLOB");
            entity.Property(message => message.AttachmentContentType).HasColumnType("TEXT");
            entity.Property(message => message.AttachmentName).HasColumnType("TEXT");
            entity.Property(message => message.RecipientId).HasColumnType("INTEGER");
            entity.Property(message => message.SenderId).HasColumnType("INTEGER");
            entity.Property(message => message.SentAt).IsRequired().HasColumnType("TEXT");
            entity.Property(message => message.Text).HasColumnType("TEXT");
            entity.HasKey(message => message.Id);
            entity.HasIndex(message => message.RecipientId);
            entity.HasIndex(message => new { message.SenderId, message.RecipientId, message.SentAt });
            entity.ToTable("DirectMessages");
            entity.HasOne<AppUser>().WithMany().HasForeignKey(message => message.RecipientId).OnDelete(DeleteBehavior.Cascade).IsRequired();
            entity.HasOne<AppUser>().WithMany().HasForeignKey(message => message.SenderId).OnDelete(DeleteBehavior.Cascade).IsRequired();
        });

        modelBuilder.Entity<LocalEmail>(entity =>
        {
            entity.Property(email => email.Id).ValueGeneratedOnAdd().HasColumnType("INTEGER").HasAnnotation("Sqlite:Autoincrement", true);
            entity.Property(email => email.AttachmentContent).HasColumnType("BLOB");
            entity.Property(email => email.AttachmentContentType).HasColumnType("TEXT");
            entity.Property(email => email.AttachmentName).HasColumnType("TEXT");
            entity.Property(email => email.Body).IsRequired().HasColumnType("TEXT");
            entity.Property(email => email.IsRead).HasColumnType("INTEGER");
            entity.Property(email => email.RecipientId).HasColumnType("INTEGER");
            entity.Property(email => email.SenderId).HasColumnType("INTEGER");
            entity.Property(email => email.SentAt).IsRequired().HasColumnType("TEXT");
            entity.Property(email => email.Subject).IsRequired().HasColumnType("TEXT");
            entity.HasKey(email => email.Id);
            entity.HasIndex(email => email.RecipientId);
            entity.HasIndex(email => email.SenderId);
            entity.ToTable("LocalEmails");
            entity.HasOne<AppUser>().WithMany().HasForeignKey(email => email.RecipientId).OnDelete(DeleteBehavior.Cascade).IsRequired();
            entity.HasOne<AppUser>().WithMany().HasForeignKey(email => email.SenderId).OnDelete(DeleteBehavior.Cascade).IsRequired();
        });
    }
}
