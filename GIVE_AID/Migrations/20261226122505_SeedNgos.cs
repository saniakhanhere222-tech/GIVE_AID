using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

#pragma warning disable CA1814 // Prefer jagged arrays over multidimensional

namespace GIVE_AID.Migrations
{
    /// <inheritdoc />
    public partial class SeedNgos : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.InsertData(
                table: "Ngos",
                columns: new[] { "Id", "Address", "ContactNumber", "Description", "Email", "IsActive", "LogoPath", "Name" },
                values: new object[,]
                {
                    { 101, "Karachi, Sindh", "0300-0000001", "Support for underprivileged children.", "info@hope.example.com", true, null, "Hope Foundation" },
                    { 102, "Lahore, Punjab", "0300-0000002", "Quality education for every child.", "info@education.example.com", true, null, "Education for All" },
                    { 103, "Islamabad, ICT", "0300-0000003", "Support for differently abled people.", "info@care.example.com", false, null, "Disability Care Trust" },
                    { 104, "Multan, Punjab", "0300-0000004", "Skills and opportunities for women.", "info@women.example.com", true, null, "Women Empowerment" },
                    { 105, "Peshawar, KPK", "0300-0000005", "Environment and tree plantation projects.", "info@green.example.com", true, null, "Green Future Trust" }
                });
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DeleteData(
                table: "Ngos",
                keyColumn: "Id",
                keyValue: 101);

            migrationBuilder.DeleteData(
                table: "Ngos",
                keyColumn: "Id",
                keyValue: 102);

            migrationBuilder.DeleteData(
                table: "Ngos",
                keyColumn: "Id",
                keyValue: 103);

            migrationBuilder.DeleteData(
                table: "Ngos",
                keyColumn: "Id",
                keyValue: 104);

            migrationBuilder.DeleteData(
                table: "Ngos",
                keyColumn: "Id",
                keyValue: 105);
        }
    }
}
