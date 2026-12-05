using Microsoft.EntityFrameworkCore.Infrastructure;
using Microsoft.EntityFrameworkCore.Migrations;

namespace TemplateApp.EntityFrameworkCore.Migrations;

[DbContext(typeof(AppDb))]
[Migration("20261208000100_AddArchiveSharing")]
public sealed class AddArchiveSharing : Migration
{
    protected override void Up(MigrationBuilder migrationBuilder)
    {
        if (ActiveProvider == "Npgsql.EntityFrameworkCore.PostgreSQL")
        {
            migrationBuilder.Sql("ALTER TABLE \"ArchiveEntries\" ADD COLUMN \"OwnerId\" integer NULL;");
            migrationBuilder.Sql("CREATE TABLE \"ArchiveShares\" (\"ArchiveEntryId\" text NOT NULL, \"UserId\" integer NOT NULL, \"SharedAt\" timestamp with time zone NOT NULL, CONSTRAINT \"PK_ArchiveShares\" PRIMARY KEY (\"ArchiveEntryId\", \"UserId\"), CONSTRAINT \"FK_ArchiveShares_ArchiveEntries_ArchiveEntryId\" FOREIGN KEY (\"ArchiveEntryId\") REFERENCES \"ArchiveEntries\" (\"Id\") ON DELETE CASCADE, CONSTRAINT \"FK_ArchiveShares_Users_UserId\" FOREIGN KEY (\"UserId\") REFERENCES \"Users\" (\"Id\") ON DELETE CASCADE);");
            migrationBuilder.Sql("CREATE INDEX \"IX_ArchiveEntries_OwnerId\" ON \"ArchiveEntries\" (\"OwnerId\"); CREATE INDEX \"IX_ArchiveShares_UserId\" ON \"ArchiveShares\" (\"UserId\");");
            return;
        }
        if (ActiveProvider != "Microsoft.EntityFrameworkCore.Sqlite")
            throw new NotSupportedException($"The database provider '{ActiveProvider}' is not supported by archive sharing.");

        migrationBuilder.AddColumn<int>(name: "OwnerId", table: "ArchiveEntries", type: "INTEGER", nullable: true);
        migrationBuilder.CreateIndex(name: "IX_ArchiveEntries_OwnerId", table: "ArchiveEntries", column: "OwnerId");
        migrationBuilder.CreateTable(
            name: "ArchiveShares",
            columns: table => new
            {
                ArchiveEntryId = table.Column<string>(type: "TEXT", nullable: false),
                UserId = table.Column<int>(type: "INTEGER", nullable: false),
                SharedAt = table.Column<DateTimeOffset>(type: "TEXT", nullable: false)
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_ArchiveShares", share => new { share.ArchiveEntryId, share.UserId });
                table.ForeignKey("FK_ArchiveShares_ArchiveEntries_ArchiveEntryId", share => share.ArchiveEntryId, "ArchiveEntries", "Id", onDelete: ReferentialAction.Cascade);
                table.ForeignKey("FK_ArchiveShares_Users_UserId", share => share.UserId, "Users", "Id", onDelete: ReferentialAction.Cascade);
            });
        migrationBuilder.CreateIndex(name: "IX_ArchiveShares_UserId", table: "ArchiveShares", column: "UserId");
    }

    protected override void Down(MigrationBuilder migrationBuilder)
    {
        if (ActiveProvider == "Npgsql.EntityFrameworkCore.PostgreSQL")
        {
            migrationBuilder.Sql("DROP TABLE IF EXISTS \"ArchiveShares\"; DROP INDEX IF EXISTS \"IX_ArchiveEntries_OwnerId\"; ALTER TABLE \"ArchiveEntries\" DROP COLUMN IF EXISTS \"OwnerId\";");
            return;
        }
        migrationBuilder.DropTable("ArchiveShares");
        migrationBuilder.DropIndex(name: "IX_ArchiveEntries_OwnerId", table: "ArchiveEntries");
        migrationBuilder.DropColumn(name: "OwnerId", table: "ArchiveEntries");
    }
}
