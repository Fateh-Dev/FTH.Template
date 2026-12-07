using Microsoft.EntityFrameworkCore.Infrastructure;
using Microsoft.EntityFrameworkCore.Migrations;

namespace TemplateApp.EntityFrameworkCore.Migrations;

[DbContext(typeof(AppDb))]
[Migration("20261208000400_AddVehicleImages")]
public sealed class AddVehicleImages : Migration
{
    protected override void Up(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.AddColumn<string>(
            name: "ImageData",
            table: "Vehicles",
            type: "TEXT",
            nullable: true);

        migrationBuilder.AddColumn<string>(
            name: "ThumbnailData",
            table: "Vehicles",
            type: "TEXT",
            nullable: true);
    }

    protected override void Down(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.DropColumn(name: "ImageData", table: "Vehicles");
        migrationBuilder.DropColumn(name: "ThumbnailData", table: "Vehicles");
    }
}
