using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

#pragma warning disable CA1814 // Prefer jagged arrays over multidimensional

namespace GIVE_AID.Migrations
{
    /// <inheritdoc />
    public partial class SeedParticipants : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.InsertData(
                table: "Users",
                columns: new[] { "Id", "City", "CreatedAt", "Email", "FullName", "IsActive", "Occupation", "Organization", "PasswordHash", "PhoneNumber", "Role" },
                values: new object[,]
                {
                    { 101, "Karachi", new DateTime(2026, 1, 5, 0, 0, 0, 0, DateTimeKind.Unspecified), "ayesha@seed.example.com", "Ayesha Khan", true, null, null, "TEST-ONLY", "0300-0000011", "User" },
                    { 102, "Lahore", new DateTime(2026, 1, 5, 0, 0, 0, 0, DateTimeKind.Unspecified), "ali@seed.example.com", "Muhammad Ali", true, null, null, "TEST-ONLY", "0300-0000012", "User" },
                    { 103, "Islamabad", new DateTime(2026, 1, 5, 0, 0, 0, 0, DateTimeKind.Unspecified), "sara@seed.example.com", "Sara Ahmed", true, null, null, "TEST-ONLY", "0300-0000013", "User" },
                    { 104, "Multan", new DateTime(2026, 1, 5, 0, 0, 0, 0, DateTimeKind.Unspecified), "fatima@seed.example.com", "Fatima Noor", true, null, null, "TEST-ONLY", "0300-0000014", "User" },
                    { 105, "Peshawar", new DateTime(2026, 1, 5, 0, 0, 0, 0, DateTimeKind.Unspecified), "usman@seed.example.com", "Usman Tariq", true, null, null, "TEST-ONLY", "0300-0000015", "User" },
                    { 106, "Karachi", new DateTime(2026, 1, 5, 0, 0, 0, 0, DateTimeKind.Unspecified), "ahmed@seed.example.com", "Ahmed Raza", true, null, null, "TEST-ONLY", "0300-0000016", "User" }
                });

            migrationBuilder.InsertData(
                table: "ProgrammeParticipants",
                columns: new[] { "Id", "AdminRemark", "ContactNumber", "CreatedAt", "Message", "ProgrammeId", "Status", "UserId" },
                values: new object[,]
                {
                    { 101, null, null, new DateTime(2026, 1, 5, 0, 0, 0, 0, DateTimeKind.Unspecified), "I would like to volunteer as a teaching assistant.", 101, 1, 101 },
                    { 102, null, null, new DateTime(2026, 1, 5, 0, 0, 0, 0, DateTimeKind.Unspecified), "I can help students with computer basics.", 102, 1, 102 },
                    { 103, null, null, new DateTime(2026, 1, 5, 0, 0, 0, 0, DateTimeKind.Unspecified), "I want to support accessible learning.", 103, 0, 103 },
                    { 104, null, null, new DateTime(2026, 1, 5, 0, 0, 0, 0, DateTimeKind.Unspecified), "I want to join the skills training.", 104, 1, 104 },
                    { 105, null, null, new DateTime(2026, 1, 5, 0, 0, 0, 0, DateTimeKind.Unspecified), "I am interested in leadership activities.", 105, 0, 105 },
                    { 106, "Seats are full.", null, new DateTime(2026, 1, 5, 0, 0, 0, 0, DateTimeKind.Unspecified), "I need career guidance.", 107, 2, 106 }
                });
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DeleteData(
                table: "ProgrammeParticipants",
                keyColumn: "Id",
                keyValue: 101);

            migrationBuilder.DeleteData(
                table: "ProgrammeParticipants",
                keyColumn: "Id",
                keyValue: 102);

            migrationBuilder.DeleteData(
                table: "ProgrammeParticipants",
                keyColumn: "Id",
                keyValue: 103);

            migrationBuilder.DeleteData(
                table: "ProgrammeParticipants",
                keyColumn: "Id",
                keyValue: 104);

            migrationBuilder.DeleteData(
                table: "ProgrammeParticipants",
                keyColumn: "Id",
                keyValue: 105);

            migrationBuilder.DeleteData(
                table: "ProgrammeParticipants",
                keyColumn: "Id",
                keyValue: 106);

            migrationBuilder.DeleteData(
                table: "Users",
                keyColumn: "Id",
                keyValue: 101);

            migrationBuilder.DeleteData(
                table: "Users",
                keyColumn: "Id",
                keyValue: 102);

            migrationBuilder.DeleteData(
                table: "Users",
                keyColumn: "Id",
                keyValue: 103);

            migrationBuilder.DeleteData(
                table: "Users",
                keyColumn: "Id",
                keyValue: 104);

            migrationBuilder.DeleteData(
                table: "Users",
                keyColumn: "Id",
                keyValue: 105);

            migrationBuilder.DeleteData(
                table: "Users",
                keyColumn: "Id",
                keyValue: 106);
        }
    }
}
