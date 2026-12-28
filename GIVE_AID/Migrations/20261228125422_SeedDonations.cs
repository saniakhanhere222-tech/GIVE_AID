using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

#pragma warning disable CA1814 // Prefer jagged arrays over multidimensional

namespace GIVE_AID.Migrations
{
    /// <inheritdoc />
    public partial class SeedDonations : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.InsertData(
                table: "Donations",
                columns: new[] { "Id", "Amount", "CardLast4", "CardholderName", "CauseId", "CreatedAt", "PaymentMethod", "PaymentStatus", "TransactionReference", "UserId" },
                values: new object[,]
                {
                    { 101, 10000m, null, null, 101, new DateTime(2026, 12, 5, 10, 30, 0, 0, DateTimeKind.Unspecified), 0, 1, "SEED-000101", 101 },
                    { 102, 5000m, null, null, 102, new DateTime(2026, 12, 12, 11, 0, 0, 0, DateTimeKind.Unspecified), 1, 1, "SEED-000102", 102 },
                    { 103, 8000m, null, null, 103, new DateTime(2026, 11, 20, 9, 15, 0, 0, DateTimeKind.Unspecified), 2, 1, "SEED-000103", 103 },
                    { 104, 12000m, null, null, 104, new DateTime(2026, 12, 18, 14, 45, 0, 0, DateTimeKind.Unspecified), 0, 0, "SEED-000104", 104 },
                    { 105, 7500m, null, null, 106, new DateTime(2026, 10, 8, 16, 20, 0, 0, DateTimeKind.Unspecified), 1, 1, "SEED-000105", 105 },
                    { 106, 15000m, null, null, 105, new DateTime(2026, 12, 20, 12, 0, 0, 0, DateTimeKind.Unspecified), 2, 2, "SEED-000106", 106 }
                });
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DeleteData(
                table: "Donations",
                keyColumn: "Id",
                keyValue: 101);

            migrationBuilder.DeleteData(
                table: "Donations",
                keyColumn: "Id",
                keyValue: 102);

            migrationBuilder.DeleteData(
                table: "Donations",
                keyColumn: "Id",
                keyValue: 103);

            migrationBuilder.DeleteData(
                table: "Donations",
                keyColumn: "Id",
                keyValue: 104);

            migrationBuilder.DeleteData(
                table: "Donations",
                keyColumn: "Id",
                keyValue: 105);

            migrationBuilder.DeleteData(
                table: "Donations",
                keyColumn: "Id",
                keyValue: 106);
        }
    }
}
