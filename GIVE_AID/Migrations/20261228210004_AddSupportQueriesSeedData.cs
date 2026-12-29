using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

#pragma warning disable CA1814 // Prefer jagged arrays over multidimensional

namespace GIVE_AID.Migrations
{
    /// <inheritdoc />
    public partial class AddSupportQueriesSeedData : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.InsertData(
                table: "SupportQueries",
                columns: new[] { "Id", "CreatedAt", "Email", "Message", "Name", "RepliedAt", "Reply", "Status", "Subject", "UserId" },
                values: new object[,]
                {
                    { 101, new DateTime(2026, 12, 10, 10, 30, 0, 0, DateTimeKind.Unspecified), "ayesha@seed.example.com", "I made a donation but have not received any confirmation. Can you please check my payment?", "Ayesha Khan", null, null, 0, 0, 101 },
                    { 102, new DateTime(2026, 12, 12, 11, 0, 0, 0, DateTimeKind.Unspecified), "ali@seed.example.com", "I am unable to log in to my account. Please guide me on how to reset my password.", "Muhammad Ali", null, null, 0, 1, 102 },
                    { 103, new DateTime(2026, 12, 15, 9, 15, 0, 0, DateTimeKind.Unspecified), "hassan@example.com", "I would like to know how I can participate in your NGO programmes as a volunteer.", "Hassan Ahmed", null, null, 0, 2, null },
                    { 104, new DateTime(2026, 12, 16, 10, 0, 0, 0, DateTimeKind.Unspecified), "sara@seed.example.com", "I want to know more about the mission and activities of GIVE-AID.", "Sara Ahmed", new DateTime(2026, 12, 18, 12, 0, 0, 0, DateTimeKind.Unspecified), "Thank you for contacting GIVE-AID. We work with NGOs to support communities through education, healthcare and other welfare programmes.", 1, 3, 103 },
                    { 105, new DateTime(2026, 12, 17, 13, 0, 0, 0, DateTimeKind.Unspecified), "zainab@example.com", "Which payment methods are available for making donations?", "Zainab Malik", new DateTime(2026, 12, 20, 14, 30, 0, 0, DateTimeKind.Unspecified), "Thank you for your interest. Currently, you can make donations using Card, JazzCash and EasyPaisa.", 1, 0, null },
                    { 106, new DateTime(2026, 12, 19, 9, 30, 0, 0, DateTimeKind.Unspecified), "fatima@seed.example.com", "Are there any women empowerment programmes available in Multan?", "Fatima Noor", new DateTime(2026, 12, 22, 11, 0, 0, 0, DateTimeKind.Unspecified), "Yes, we have women skills development initiatives. Please visit our Programmes section to explore available opportunities.", 1, 2, 104 }
                });
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DeleteData(
                table: "SupportQueries",
                keyColumn: "Id",
                keyValue: 101);

            migrationBuilder.DeleteData(
                table: "SupportQueries",
                keyColumn: "Id",
                keyValue: 102);

            migrationBuilder.DeleteData(
                table: "SupportQueries",
                keyColumn: "Id",
                keyValue: 103);

            migrationBuilder.DeleteData(
                table: "SupportQueries",
                keyColumn: "Id",
                keyValue: 104);

            migrationBuilder.DeleteData(
                table: "SupportQueries",
                keyColumn: "Id",
                keyValue: 105);

            migrationBuilder.DeleteData(
                table: "SupportQueries",
                keyColumn: "Id",
                keyValue: 106);
        }
    }
}
