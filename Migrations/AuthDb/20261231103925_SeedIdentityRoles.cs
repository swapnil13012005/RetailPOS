using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

#pragma warning disable CA1814 // Prefer jagged arrays over multidimensional

namespace RetailPOS.Migrations.AuthDb;

/// <inheritdoc />
public partial class _20261231103925_SeedIdentityRoles : Migration
{
    /// <inheritdoc />
    protected override void Up(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.InsertData(
            table: "AspNetRoles",
            columns: new[] { "Id", "ConcurrencyStamp", "Name", "NormalizedName" },
            values: new object[,]
            {
                { "08f6a98b-cca0-4e7c-af43-203490c1faca", "08f6a98b-cca0-4e7c-af43-203490c1faca", "Admin", "ADMIN" },
                { "9af32750-1f57-4b8e-ab75-1d57f3ea98c6", "9af32750-1f57-4b8e-ab75-1d57f3ea98c6", "Cashier", "CASHIER" }
            });
    }

    /// <inheritdoc />
    protected override void Down(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.DeleteData(
            table: "AspNetRoles",
            keyColumn: "Id",
            keyValue: "08f6a98b-cca0-4e7c-af43-203490c1faca");

        migrationBuilder.DeleteData(
            table: "AspNetRoles",
            keyColumn: "Id",
            keyValue: "9af32750-1f57-4b8e-ab75-1d57f3ea98c6");
    }
}
