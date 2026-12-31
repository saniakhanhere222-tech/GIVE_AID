using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

#pragma warning disable CA1814 // Prefer jagged arrays over multidimensional

namespace GIVE_AID.Migrations
{
    /// <inheritdoc />
    public partial class SeedCauses : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.InsertData(
                table: "Causes",
                columns: new[] { "Id", "Description", "IconPath", "ImagePath", "IsActive", "Name" },
                values: new object[,]
                {
                    { 101, "Support underprivileged children for a brighter future.", "fa-solid fa-children", null, true, "Children" },
                    { 102, "Provide quality education for all.", "fa-solid fa-book-open", null, true, "Education" },
                    { 103, "Support differently abled individuals.", "fa-solid fa-wheelchair", null, true, "Disabled" },
                    { 104, "Empower women through skills and opportunities.", "fa-solid fa-person-dress", null, true, "Women Empowerment" },
                    { 105, "Invest in youth for a better tomorrow.", "fa-solid fa-people-group", null, true, "Youth Development" },
                    { 106, "Care and support for senior citizens.", "fa-solid fa-person-cane", null, true, "Elderly Care" }
                });
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DeleteData(
                table: "Causes",
                keyColumn: "Id",
                keyValue: 101);

            migrationBuilder.DeleteData(
                table: "Causes",
                keyColumn: "Id",
                keyValue: 102);

            migrationBuilder.DeleteData(
                table: "Causes",
                keyColumn: "Id",
                keyValue: 103);

            migrationBuilder.DeleteData(
                table: "Causes",
                keyColumn: "Id",
                keyValue: 104);

            migrationBuilder.DeleteData(
                table: "Causes",
                keyColumn: "Id",
                keyValue: 105);

            migrationBuilder.DeleteData(
                table: "Causes",
                keyColumn: "Id",
                keyValue: 106);
        }
    }
}
