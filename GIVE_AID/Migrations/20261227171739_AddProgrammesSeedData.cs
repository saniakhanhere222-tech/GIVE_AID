using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

#pragma warning disable CA1814 // Prefer jagged arrays over multidimensional

namespace GIVE_AID.Migrations
{
    /// <inheritdoc />
    public partial class AddProgrammesSeedData : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.InsertData(
                table: "Programmes",
                columns: new[] { "Id", "CauseId", "Description", "EndDate", "ImagePath", "IsActive", "Location", "NgoId", "ShortDescription", "StartDate", "Title" },
                values: new object[,]
                {
                    { 101, 101, "This programme supports children by providing educational resources, learning facilities and academic guidance.", new DateTime(2026, 6, 30, 0, 0, 0, 0, DateTimeKind.Unspecified), null, true, "Karachi, Sindh", 101, "Providing quality education to underprivileged children.", new DateTime(2026, 1, 10, 0, 0, 0, 0, DateTimeKind.Unspecified), "Free Education for Every Child" },
                    { 102, 102, "An educational initiative providing computer training and digital learning opportunities to students.", new DateTime(2026, 8, 31, 0, 0, 0, 0, DateTimeKind.Unspecified), null, true, "Lahore, Punjab", 102, "Helping students develop essential digital skills.", new DateTime(2026, 2, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), "Digital Learning Initiative" },
                    { 103, 103, "Supporting differently abled individuals through accessible educational resources and learning assistance.", null, null, true, "Islamabad, ICT", 103, "Creating better learning opportunities for disabled individuals.", new DateTime(2026, 3, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), "Accessible Learning Support" },
                    { 104, 104, "Providing vocational training and skill development opportunities to help women become financially independent.", new DateTime(2026, 5, 30, 0, 0, 0, 0, DateTimeKind.Unspecified), null, true, "Multan, Punjab", 104, "Empowering women through practical skills and training.", new DateTime(2026, 1, 15, 0, 0, 0, 0, DateTimeKind.Unspecified), "Women Skills Development" },
                    { 105, 105, "Encouraging young people to participate in community activities and develop leadership abilities.", new DateTime(2026, 9, 30, 0, 0, 0, 0, DateTimeKind.Unspecified), null, true, "Peshawar, KPK", 105, "Developing leadership and teamwork skills among young people.", new DateTime(2026, 4, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), "Youth Leadership Programme" },
                    { 106, 106, "Supporting elderly people through community care, essential supplies and social support.", null, null, false, "Karachi, Sindh", 101, "Providing care and assistance to senior citizens.", new DateTime(2026, 2, 15, 0, 0, 0, 0, DateTimeKind.Unspecified), "Elderly Care and Support" },
                    { 107, 105, "Providing career counselling, mentorship and professional development guidance to young people.", new DateTime(2026, 10, 31, 0, 0, 0, 0, DateTimeKind.Unspecified), null, true, "Lahore, Punjab", 102, "Helping young people explore career and employment opportunities.", new DateTime(2026, 5, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), "Youth Career Guidance" },
                    { 108, 102, "Offering community-based educational workshops to improve learning access and awareness.", new DateTime(2026, 7, 15, 0, 0, 0, 0, DateTimeKind.Unspecified), null, false, "Multan, Punjab", 104, "Organising educational workshops for local communities.", new DateTime(2026, 3, 15, 0, 0, 0, 0, DateTimeKind.Unspecified), "Community Education Workshops" }
                });
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DeleteData(
                table: "Programmes",
                keyColumn: "Id",
                keyValue: 101);

            migrationBuilder.DeleteData(
                table: "Programmes",
                keyColumn: "Id",
                keyValue: 102);

            migrationBuilder.DeleteData(
                table: "Programmes",
                keyColumn: "Id",
                keyValue: 103);

            migrationBuilder.DeleteData(
                table: "Programmes",
                keyColumn: "Id",
                keyValue: 104);

            migrationBuilder.DeleteData(
                table: "Programmes",
                keyColumn: "Id",
                keyValue: 105);

            migrationBuilder.DeleteData(
                table: "Programmes",
                keyColumn: "Id",
                keyValue: 106);

            migrationBuilder.DeleteData(
                table: "Programmes",
                keyColumn: "Id",
                keyValue: 107);

            migrationBuilder.DeleteData(
                table: "Programmes",
                keyColumn: "Id",
                keyValue: 108);
        }
    }
}
