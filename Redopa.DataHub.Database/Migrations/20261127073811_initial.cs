using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Redopa.DataHub.Database.Migrations;

/// <inheritdoc />
public partial class _20261127073811_initial : Migration
{
    /// <inheritdoc />
    protected override void Up(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.CreateTable(
            name: "Users",
            columns: table => new
            {
                Id = table.Column<Guid>(type: "uuid", nullable: false),
                FirstName = table.Column<string>(type: "text", nullable: false),
                LastName = table.Column<string>(type: "text", nullable: false),
                UserCode = table.Column<string>(type: "text", nullable: false),
                Email = table.Column<string>(type: "text", nullable: false),
                Mobile = table.Column<string>(type: "text", nullable: false),
                AlternateMobile = table.Column<string>(type: "text", nullable: false),
                StatusId = table.Column<Guid>(type: "uuid", nullable: false),
                AddedDateTime = table.Column<DateTime>(type: "timestamp with time zone", nullable: false, defaultValueSql: "CURRENT_TIMESTAMP"),
                IsDeleted = table.Column<bool>(type: "boolean", nullable: false, defaultValue: false),
                IsGlobalAdmin = table.Column<bool>(type: "boolean", nullable: false, defaultValue: false),
                IsAdmin = table.Column<bool>(type: "boolean", nullable: false, defaultValue: false),
                IsRestaurantAdmin = table.Column<bool>(type: "boolean", nullable: false, defaultValue: false),
                IsDelivery = table.Column<bool>(type: "boolean", nullable: false, defaultValue: false)
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_Users", x => x.Id);
            });

        migrationBuilder.InsertData(
            table: "Users",
            columns: new[] { "Id", "AlternateMobile", "Email", "FirstName", "IsGlobalAdmin", "LastName", "Mobile", "StatusId", "UserCode" },
            values: new object[] { new Guid("e0731e5d-8a50-4a5e-8690-6d84924c9be9"), "", "abc@abc.com", "Global", true, "Admin", "9810856345", new Guid("b311fdb8-bd3b-48fc-9276-9158dfb32a95"), "1234" });

        migrationBuilder.CreateIndex(
            name: "IX_Users_Mobile",
            table: "Users",
            column: "Mobile",
            unique: true);
    }

    /// <inheritdoc />
    protected override void Down(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.DropTable(
            name: "Users");
    }
}
